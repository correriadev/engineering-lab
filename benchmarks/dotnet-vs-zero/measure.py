#!/usr/bin/env python3
"""Measure deployable files and verify identical output from the small programs."""

import hashlib
import json
import os
import subprocess
import sys
from pathlib import Path


def measure(folder, name):
    files = []
    for root, dirs, names in os.walk(folder):
        dirs[:] = [directory for directory in dirs if not directory.endswith(".dSYM")]
        for filename in names:
            if not filename.endswith((".pdb", ".dbg")):
                path = Path(root) / filename
                files.append({"path": str(path.relative_to(folder)), "bytes": path.stat().st_size})
    executable = folder / name
    return {"executable_bytes": executable.stat().st_size,
            "executable_sha256": hashlib.sha256(executable.read_bytes()).hexdigest(),
            "distribution_bytes": sum(file["bytes"] for file in files),
            "file_count": len(files), "files": sorted(files, key=lambda file: file["path"])}


def main(output_dir, dotnet_root):
    output_dir = Path(output_dir)
    measurements = {}
    for mode in ("fdd", "selfcontained", "aot", "zero"):
        folder = output_dir / mode
        result = measure(folder, "Hello")
        run = subprocess.run([str(folder / "Hello")], text=True, capture_output=True,
                             env=dict(os.environ, DOTNET_ROOT=dotnet_root), timeout=15)
        result["exit_code"] = run.returncode
        result["stdout"] = run.stdout
        result["stderr"] = run.stderr
        result["correct_output"] = run.returncode == 0 and run.stdout == "Hello from the benchmark!\n"
        measurements[mode] = result
    for mode in ("participant-fdd", "participant-selfcontained", "participant-aot"):
        measurements[mode] = measure(output_dir / mode, "Pix.Participant")
    print(json.dumps(measurements, indent=2, ensure_ascii=False))
    return 0 if all(measurements[mode]["correct_output"] for mode in ("fdd", "selfcontained", "aot", "zero")) else 1


if __name__ == "__main__":
    if len(sys.argv) != 3:
        raise SystemExit("usage: measure.py OUTPUT_DIR DOTNET_ROOT")
    raise SystemExit(main(*sys.argv[1:]))
