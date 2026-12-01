"""Map VSTest class/method identifiers to the two checked-in pattern manifests."""
import json
from collections import Counter
from pathlib import Path

EXPECTED = {"Pix.Lessons.Core": 91, "Pix.Lessons.Operations": 101}


def load_catalogue(repo):
    lookup = {}
    names = set()
    for project, expected_count in EXPECTED.items():
        records = json.loads((repo / "lessons" / project / "catalog.json").read_text(encoding="utf-8"))
        if len(records) != expected_count:
            raise ValueError(f"{project}: expected {expected_count} manifest entries, found {len(records)}")
        for record in records:
            name = record["pattern"]
            key = (project + ".Tests", record["testClass"], record["testMethod"])
            if name in names or key in lookup:
                raise ValueError(f"Duplicated pattern or test mapping: {name} {key}")
            if not record["scenario"] or not record["counterexample"] or not record["capability"]:
                raise ValueError(f"Missing lesson evidence description: {name}")
            names.add(name)
            lookup[key] = record
    return lookup


def key_for(suite, case):
    return suite, case["group"], case.get("method", "").partition("(")[0].split(".")[-1]


def verify_coverage(lookup, seen, unmapped, target):
    missing = sorted(lesson["pattern"] for key, lesson in lookup.items() if key not in seen)
    counts = Counter(k[0] for k in seen if k in lookup)
    report = {"expected": len(lookup), "observed": len(lookup.keys() & seen), "suites": dict(counts),
              "missingPatterns": missing, "unmappedLessonTests": sorted(unmapped)}
    target.write_text(json.dumps(report, indent=2, ensure_ascii=False), encoding="utf-8")
    return not missing and not unmapped
