#!/usr/bin/env python3
"""Create and validate a digest-only release manifest."""
import argparse
import json
import re
from pathlib import Path

SERVICES = ("psp", "worker", "participant")
SHA = re.compile(r"^[0-9a-f]{40}$")
DIGEST = re.compile(r"^sha256:[0-9a-f]{64}$")
IMAGE = re.compile(r"^ghcr\.io/[a-z0-9_.-]+/[a-z0-9_.-]+-pix-(psp|worker|participant)@sha256:[0-9a-f]{64}$")
LOCAL_IMAGE = re.compile(r"^localhost:5000/[a-z0-9_.-]+-pix-(psp|worker|participant)@sha256:[0-9a-f]{64}$")


def validate(manifest, allow_local=False):
    if set(manifest) != {"schema", "databaseSchemaVersion", "commit", "images"} or manifest["schema"] != 1 or manifest["databaseSchemaVersion"] != 1:
        raise ValueError("invalid release schema")
    if not isinstance(manifest["commit"], str) or not SHA.fullmatch(manifest["commit"]):
        raise ValueError("invalid commit")
    images = manifest["images"]
    if not isinstance(images, dict) or set(images) != set(SERVICES):
        raise ValueError("expected exactly the three service images")
    for service, image in images.items():
        match = (IMAGE.fullmatch(image) or (LOCAL_IMAGE.fullmatch(image) if allow_local else None)) if isinstance(image, str) else None
        if not match or match.group(1) != service:
            raise ValueError(f"invalid digest reference for {service}")
    if len({image.split('@')[0].rsplit('-pix-', 1)[0] for image in images.values()}) != 1:
        raise ValueError("image repositories do not match")
    return manifest


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--commit", required=True)
    parser.add_argument("--repository", required=True, help="lowercase owner/repository")
    parser.add_argument("--output", required=True)
    parser.add_argument("--allow-local-registry", action="store_true", help="only for an isolated CI registry")
    for service in SERVICES:
        parser.add_argument("--" + service, required=True, help="sha256 digest")
    args = parser.parse_args()
    for service in SERVICES:
        if not DIGEST.fullmatch(getattr(args, service)):
            parser.error(f"invalid digest for {service}")
    prefix = "localhost:5000/" if args.allow_local_registry else "ghcr.io/"
    manifest = validate({"schema": 1, "databaseSchemaVersion": 1, "commit": args.commit,
                         "images": {name: f"{prefix}{args.repository}-pix-{name}@{getattr(args, name)}"
                                    for name in SERVICES}}, allow_local=args.allow_local_registry)
    Path(args.output).write_text(json.dumps(manifest, indent=2) + "\n", encoding="utf-8")


if __name__ == "__main__":
    main()
