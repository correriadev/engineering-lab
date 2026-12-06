#!/usr/bin/env python3
"""Compare executable sizes after checking their output against the same string."""

import hashlib
import json
import subprocess
import sys
from pathlib import Path

from measure import measure


def inspect(path, expected):
    executable = Path(path)
    run = subprocess.run([str(executable)], capture_output=True, text=True, timeout=15)
    return {"executable": str(executable), "bytes": executable.stat().st_size,
            "sha256": hashlib.sha256(executable.read_bytes()).hexdigest(),
            "exit_code": run.returncode, "stdout": run.stdout, "stderr": run.stderr,
            "correct_output": run.returncode == 0 and run.stdout == expected + "\n"}


if __name__ == "__main__":
    if len(sys.argv) not in (4, 6):
        raise SystemExit("usage: measure_pair.py EXPECTED_OUTPUT AOT_EXECUTABLE ZERO_EXECUTABLE [FDD_EXECUTABLE SELF_CONTAINED_EXECUTABLE]")
    results = {"native_aot": inspect(sys.argv[2], sys.argv[1]),
               "fork_zero": inspect(sys.argv[3], sys.argv[1])}
    if len(sys.argv) == 6:
        for label, path in (("framework_dependent", sys.argv[4]), ("self_contained", sys.argv[5])):
            results[label] = inspect(path, sys.argv[1])
            results[label].update(measure(Path(path).parent, Path(path).name))
    print(json.dumps(results, indent=2, ensure_ascii=False))
    raise SystemExit(0 if all(result["correct_output"] for result in results.values()) else 1)
