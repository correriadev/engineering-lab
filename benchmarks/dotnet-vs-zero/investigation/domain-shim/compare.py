#!/usr/bin/env python3
"""Compare valid and invalid payment validation in isolated child processes."""

import json
import os
import resource
import subprocess
import sys


def run(executable, invalid, dotnet_root):
    def no_core():
        resource.setrlimit(resource.RLIMIT_CORE, (0, 0))

    completed = subprocess.run([executable] + (["invalid"] if invalid else []),
                               capture_output=True, text=True, timeout=10,
                               env=dict(os.environ, DOTNET_ROOT=dotnet_root), preexec_fn=no_core)
    return {"returncode": completed.returncode, "stdout": completed.stdout, "stderr": completed.stderr}


if __name__ == "__main__":
    if len(sys.argv) != 4:
        raise SystemExit("usage: compare.py DOTNET_ROOT DOTNET_EXECUTABLE ZERO_EXECUTABLE")
    results = {}
    for invalid, label in ((False, "valid"), (True, "invalid")):
        baseline = run(sys.argv[2], invalid, sys.argv[1])
        candidate = run(sys.argv[3], invalid, sys.argv[1])
        results[label] = {"dotnet": baseline, "zero": candidate,
                          "same_output_and_status": baseline == candidate}
    print(json.dumps(results, indent=2, ensure_ascii=False))
    raise SystemExit(0 if all(case["same_output_and_status"] for case in results.values()) else 1)
