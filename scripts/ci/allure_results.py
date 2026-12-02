"""Convert actual TRX / JUnit cases to Allure 2 results, preserving case outcomes."""
import argparse
import hashlib
import json
import os
import re
import shutil
import uuid
from datetime import datetime
from pathlib import Path
from xml.etree import ElementTree as ET

from catalogue import key_for, load_catalogue, verify_coverage
from sanitize_evidence import clean_tree


def plain_tags(root):
    for element in root.iter():
        element.tag = element.tag.rsplit("}", 1)[-1]
    return root


def milliseconds(value):
    return int(datetime.fromisoformat(value.replace("Z", "+00:00")).timestamp() * 1000)


def test_layer(suite):
    if suite == "bruno":
        return "Contrato HTTP"
    if "Integration" in suite:
        return "Integração"
    if "E2E" in suite or "Sample" in suite:
        return "Ponta a ponta"
    if suite in {"sidecar", "redelivery", "process-recovery", "upgrade", "operations"}:
        return "Operação"
    if "Lessons" in suite:
        return "Padrões e contrapontos"
    return "Unidade e componente"


def parse_trx(root):
    decisions = {"Passed": "passed", "Failed": "failed", "NotExecuted": "skipped",
                 "Inconclusive": "broken", "Aborted": "broken", "Timeout": "broken"}
    definitions = {node.get("id"): node for node in root.findall("./TestDefinitions/UnitTest")}
    for item in root.findall("./Results/UnitTestResult"):
        definition = definitions.get(item.get("testId"))
        method = definition.find("TestMethod") if definition is not None else None
        class_name = method.get("className", "").split(",")[0] if method is not None else ""
        name = item.attrib["testName"]
        start = milliseconds(item.attrib["startTime"])
        stop = milliseconds(item.attrib["endTime"])
        yield dict(name=name, group=class_name, method=method.get("name", name) if method is not None else name, status=decisions.get(item.get("outcome"), "broken"),
                   start=start, stop=stop, message=item.findtext("./Output/ErrorInfo/Message", ""),
                   trace=item.findtext("./Output/ErrorInfo/StackTrace", ""),
                   output=item.findtext("./Output/StdOut", ""))


def parse_junit(root, start):
    for item in root.iter("testcase"):
        status, message, trace = "passed", "", ""
        for tag, outcome in [("error", "broken"), ("failure", "failed"), ("skipped", "skipped")]:
            issue = item.find(tag)
            if issue is not None:
                status, message, trace = outcome, issue.get("message", ""), issue.text or ""
                break
        stop = start + round(1000 * float(item.get("time") or 0))
        yield dict(name=item.attrib["name"], group=item.get("classname", ""), status=status,
                   start=start, stop=stop, message=message, trace=trace, output=item.findtext("system-out", ""))
        start = stop


def additional_evidence(output, suite, text, run_id, browser_artifacts):
    if suite == "Pix.Sample.Tests" and browser_artifacts is not None:
        marker = re.search(r"PIX_BROWSER_CAPTURE=(receipt-[0-9a-f]{32}\.png)(?:\s|$)", text)
        if marker:
            path = (browser_artifacts / marker.group(1)).resolve()
            if path.parent != browser_artifacts.resolve() or not path.is_file() or path.stat().st_size > 5 * 1024 * 1024:
                raise ValueError("Invalid Chromium screenshot referenced by the test")
            with path.open("rb") as stream:
                if stream.read(8) != b"\x89PNG\r\n\x1a\n":
                    raise ValueError("Chromium attachment is not a PNG")
            target = f"{run_id}-attachment.png"
            shutil.copyfile(path, output / target)
            return [{"name":"Tela do pagador", "type":"image/png", "source":target}]
    if suite in {"sidecar", "redelivery", "process-recovery", "upgrade", "operations"}:
        events = []
        for line in text.splitlines():
            if line.lstrip().startswith("{"):
                try:
                    item = json.loads(line)
                except ValueError:
                    continue
                if isinstance(item, dict):
                    events.append(item)
        if events:
            target = f"{run_id}-attachment.json"
            (output / target).write_text(json.dumps(events, indent=2, ensure_ascii=False), encoding="utf-8")
            return [{"name":"Evidência operacional", "type":"application/json", "source":target}]
    return []


def emit(output, suite, case, lesson=None, browser_artifacts=None):
    full_name = f"{suite}/{case['group']}/{case['name']}"
    case_id = hashlib.sha256(full_name.encode()).hexdigest()
    run_id = str(uuid.uuid4())
    result = {key: case[key] for key in ("name", "start", "stop", "status")}
    result.update(uuid=run_id, historyId=case_id, testCaseId=case_id, fullName=full_name,
                  statusDetails={"message": case["message"], "trace": case["trace"]},
                  labels=[{"name": "parentSuite", "value": test_layer(suite)},
                          {"name": "suite", "value": suite},
                          {"name": "subSuite", "value": case["group"] or suite},
                          {"name": "epic", "value": "Pix"},
                          {"name": "feature", "value": lesson["capability"] if lesson else test_layer(suite)},
                          {"name": "story", "value": lesson["pattern"] if lesson else case["name"]}])
    if lesson:
        if lesson.get("source", "").startswith("https://"):
            result["links"] = [{"type": "tms", "name": lesson["pattern"], "url": lesson["source"]}]
        result["labels"].extend([{"name": "tag", "value": f"Módulo {int(lesson['module']):02}"},
                                  {"name": "tag", "value": "Padrão e contraexemplo"}])
        result["description"] = (f"**Experimento**\n\n{lesson['scenario']}\n\n"
                                 f"**Contraexemplo**\n\n{lesson['counterexample']}\n\n"
                                 f"**Prova executada**\n\n`{lesson['testClass']}.{lesson['testMethod']}`")
        if lesson.get("limits"):
            result["description"] += f"\n\n**Limites da evidência**\n\n{lesson['limits']}"
    if case["output"].strip():
        attachment = f"{run_id}-attachment.txt"
        (output / attachment).write_text(case["output"], encoding="utf-8")
        result["attachments"] = [{"name": "Saída do teste", "type": "text/plain", "source": attachment}]
    for attachment in additional_evidence(output, suite, case["output"], run_id, browser_artifacts):
        result.setdefault("attachments", []).append(attachment)
    (output / f"{run_id}-result.json").write_text(json.dumps(result, ensure_ascii=False), encoding="utf-8")


def convert(raw, output, *, catalogue=None, coverage=None, browser_artifacts=None):
    output.mkdir(parents=True, exist_ok=True)
    total = 0
    seen = set()
    unmapped = set()
    for file in sorted(raw.iterdir()):
        if file.suffix not in {".trx", ".xml"}:
            continue
        doc = plain_tags(clean_tree(ET.parse(file).getroot()))
        if file.suffix == ".trx":
            cases = list(parse_trx(doc))
        else:
            cases = list(parse_junit(doc, int(file.stat().st_mtime * 1000)))
        if not cases:
            raise ValueError(f"No test cases in {file}")
        for case in cases:
            lesson = None
            if catalogue is not None and file.stem.startswith("Pix.Lessons."):
                key = key_for(file.stem, case)
                lesson = catalogue.get(key)
                if lesson:
                    if case["status"] not in {"skipped", "unknown"}:
                        seen.add(key)
                else:
                    unmapped.add(".".join(key))
            emit(output, file.stem, case, lesson, browser_artifacts)
        total += len(cases)
    if total == 0:
        raise ValueError(f"No test results in {raw}")
    (output / "environment.properties").write_text(f"commit={os.getenv('GITHUB_SHA', 'local')}\n", encoding="utf-8")
    print(f"{total} test cases converted to {output}")
    if coverage is not None:
        return verify_coverage(catalogue, seen, unmapped, coverage)
    return True


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("raw", type=Path)
    parser.add_argument("output", type=Path)
    parser.add_argument("--catalogue", type=Path, help="Repository root holding both lesson manifests")
    parser.add_argument("--coverage", type=Path, help="Persist exact observed and missing lesson mappings")
    parser.add_argument("--browser-artifacts", type=Path, help="Directory holding synthetic portal screenshots")
    args = parser.parse_args()
    if args.coverage and not args.catalogue:
        parser.error("--coverage requires --catalogue")
    mapping = load_catalogue(args.catalogue) if args.catalogue else None
    convert(args.raw, args.output, catalogue=mapping, coverage=args.coverage, browser_artifacts=args.browser_artifacts)
