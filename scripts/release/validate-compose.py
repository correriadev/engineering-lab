#!/usr/bin/env python3
"""Reject an accidental staging rebuild or mutable service reference."""
import json
import re
import sys

with open(sys.argv[1], encoding="utf-8") as stream:
    services = json.load(stream)["services"]
for name in ("psp", "worker", "participant"):
    item = services[name]
    if "build" in item or not re.fullmatch(r"ghcr\.io/.+@sha256:[0-9a-f]{64}", item.get("image", "")):
        raise SystemExit(f"{name} must use a digest without a build")
