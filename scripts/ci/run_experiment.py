"""Capture a real experiment and its evidence as a JUnit case for Allure."""
import argparse
import json
import subprocess
import time
from pathlib import Path
from xml.etree import ElementTree as ET


def run(name, evidence, output, command):
    evidence.unlink(missing_ok=True)  # A prior run must never make a failed run look successful.
    start = time.monotonic()
    try:
        code = subprocess.run(command, check=False).returncode
        message = f"Experiment exited with status {code}" if code else ""
    except OSError as error:
        code, message = 1, f"Could not start experiment: {type(error).__name__}"

    data = None
    try:
        data = json.loads(evidence.read_text(encoding="utf-8"))
        if not isinstance(data, dict):
            raise ValueError("Evidence must be a JSON object")
    except (OSError, ValueError):
        if not code:
            code, message = 1, "Experiment did not produce valid JSON evidence"

    suite = ET.Element("testsuite", name=name, tests="1", failures=str(int(code != 0)))
    case = ET.SubElement(suite, "testcase", name=name, classname="EngineeringLab.Experiments",
                         time=f"{time.monotonic() - start:.3f}")
    if code:
        ET.SubElement(case, "failure", message=message).text = message
    if data is not None:
        ET.SubElement(case, "system-out").text = json.dumps(data, ensure_ascii=False)
    output.parent.mkdir(parents=True, exist_ok=True)
    ET.ElementTree(suite).write(output, encoding="utf-8", xml_declaration=True)
    return code


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("--name", required=True)
    parser.add_argument("--evidence", required=True, type=Path)
    parser.add_argument("--output", required=True, type=Path)
    parser.add_argument("command", nargs=argparse.REMAINDER)
    args = parser.parse_args()
    command = args.command[1:] if args.command[:1] == ["--"] else args.command
    if not command:
        parser.error("command is required after --")
    raise SystemExit(run(args.name, args.evidence, args.output, command))
