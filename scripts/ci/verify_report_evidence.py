"""Ensure the downloadable dashboard contains the actual screenshots and operational evidence."""
import argparse
import hashlib
import json
from pathlib import Path


def verify(results, report, include_sidecar):
    indexed = {}
    for path in (report / "data" / "attachments").iterdir():
        if path.is_file():
            indexed.setdefault(path.stat().st_size, []).append(path)

    def attached(case, kind):
        for asset in case.get("attachments", []):
            if asset["type"] == kind:
                source = (results / asset["source"]).read_bytes()
                expected = hashlib.sha256(source).digest()
                if any(hashlib.sha256(path.read_bytes()).digest() == expected for path in indexed.get(len(source), [])):
                    return
        raise ValueError(f"Dashboard missing recoverable {kind} for {case['fullName']}")

    needs = {"browser": 1, "redelivery": 1, "process-recovery": 2, "upgrade": 1, "operations": 1}
    if include_sidecar:
        needs["sidecar"] = 1
    counts = {group: 0 for group in needs}
    for file in results.glob("*-result.json"):
        case = json.loads(file.read_text(encoding="utf-8"))
        suite = next(label["value"] for label in case["labels"] if label["name"] == "suite")
        if suite == "Pix.Sample.Tests" and "Pagador_inicia_pix_no_navegador" in case["name"]:
            group, kind = "browser", "image/png"
        elif suite in needs and suite != "browser":
            group, kind = suite, "application/json"
        else:
            continue
        if case["status"] != "passed":
            raise ValueError(f"Cannot validate successful journey for {case['fullName']}")
        attached(case, kind)
        counts[group] += 1
    for group, minimum in needs.items():
        if counts[group] < minimum:
            raise ValueError(f"Expected at least {minimum} {group} cases with dashboard attachments; found {counts[group]}")
    print("Dashboard evidence verified:", json.dumps(counts))


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("results", type=Path)
    parser.add_argument("report", type=Path)
    parser.add_argument("--sidecar", action="store_true")
    args = parser.parse_args()
    verify(args.results, args.report, args.sidecar)
