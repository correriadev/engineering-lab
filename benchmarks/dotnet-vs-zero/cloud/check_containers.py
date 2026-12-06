#!/usr/bin/env python3
"""Compare selected routes in disposable local participant containers."""

import json
import subprocess
import sys
import time
import urllib.error
import urllib.request


def request(url, method="GET", data=None):
    payload = None if data is None else json.dumps(data).encode()
    req = urllib.request.Request(url, data=payload, method=method)
    if payload is not None:
        req.add_header("Content-Type", "application/json")
    try:
        response = urllib.request.urlopen(req, timeout=3)
    except urllib.error.HTTPError as error:
        response = error
    with response:
        raw = response.read()
        return {"status": response.code, "body": json.loads(raw) if raw else None}


def check(image):
    result = {"image": image, "success": False, "cases": {}}
    container = subprocess.run(["docker", "run", "--detach", "--rm", "--publish", "127.0.0.1::8080", image],
                               check=True, capture_output=True, text=True, timeout=30).stdout.strip()
    try:
        mapping = subprocess.run(["docker", "port", container, "8080/tcp"], check=True,
                                 capture_output=True, text=True, timeout=10).stdout.strip().splitlines()[0]
        port = int(mapping.rsplit(":", 1)[1])
        base = f"http://127.0.0.1:{port}"
        deadline = time.monotonic() + 30
        while True:
            try:
                result["cases"]["health"] = request(base + "/health")
                break
            except (OSError, urllib.error.URLError):
                if time.monotonic() >= deadline:
                    raise RuntimeError("Timed out waiting for /health")
                time.sleep(0.2)
        data = {"payer": "payer-a", "receiver": "receiver-b", "amountCents": 8000}
        result["cases"]["settle"] = request(base + "/settlements/cloud-test", "PUT", data)
        result["cases"]["repeat"] = request(base + "/settlements/cloud-test", "PUT", data)
        result["cases"]["conflict"] = request(base + "/settlements/cloud-test", "PUT", dict(data, amountCents=9000))
        result["cases"]["statement"] = request(base + "/statement")
        cases = result["cases"]
        if [cases[key]["status"] for key in ("health", "settle", "repeat", "conflict", "statement")] != [200, 200, 200, 409, 200]:
            raise RuntimeError("Unexpected HTTP status")
        statement = cases["statement"]["body"]
        if len(statement) != 1 or statement[0].get("amountCents") != 8000:
            raise RuntimeError("Statement did not contain exactly one settlement of 8000 cents")
        result["success"] = True
    except Exception as error:
        result["error"] = str(error)
        result["logs"] = subprocess.run(["docker", "logs", container], capture_output=True,
                                        text=True, timeout=10).stdout[-4000:]
    finally:
        subprocess.run(["docker", "rm", "--force", container], capture_output=True, timeout=15)
    return result


if __name__ == "__main__":
    if len(sys.argv) != 3:
        raise SystemExit("usage: check_containers.py BASELINE_IMAGE AOT_IMAGE")
    baseline, candidate = check(sys.argv[1]), check(sys.argv[2])
    matches = baseline["success"] and candidate["success"] and baseline["cases"] == candidate["cases"]
    print(json.dumps({"baseline": baseline, "native_aot": candidate,
                      "same_statuses_and_bodies": matches}, indent=2, ensure_ascii=False))
    raise SystemExit(0 if matches else 1)
