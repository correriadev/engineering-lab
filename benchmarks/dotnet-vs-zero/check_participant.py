#!/usr/bin/env python3
"""Exercise one local Pix participant twice and check its independent statement."""

import json
import os
import socket
import subprocess
import sys
import tempfile
import time
import urllib.error
import urllib.request
from pathlib import Path


def request(url, method="GET", data=None):
    payload = None if data is None else json.dumps(data).encode()
    req = urllib.request.Request(url, data=payload, method=method)
    if payload is not None:
        req.add_header("Content-Type", "application/json")
    try:
        with urllib.request.urlopen(req, timeout=3) as response:
            return response.status, json.loads(response.read())
    except urllib.error.HTTPError as error:
        return error.code, error.read().decode(errors="replace")[:1000]


def check(executable, dotnet_root):
    with tempfile.TemporaryDirectory(prefix="pix-participant-check-") as directory:
        with socket.socket() as sock:
            sock.bind(("127.0.0.1", 0))
            port = sock.getsockname()[1]
        url = f"http://127.0.0.1:{port}"
        env = dict(os.environ, DOTNET_ROOT=dotnet_root, ASPNETCORE_URLS=url,
                   ASPNETCORE_ENVIRONMENT="Production",
                   Participant__DbPath=str(Path(directory) / "participant.db"))
        log_path = Path(directory) / "app.log"
        result = {"executable": executable, "success": False}
        with log_path.open("w+") as log:
            process = subprocess.Popen([executable], cwd=directory, env=env,
                                       stdout=log, stderr=subprocess.STDOUT)
            try:
                deadline = time.monotonic() + 15
                while True:
                    if process.poll() is not None:
                        raise RuntimeError(f"Process exited before readiness: {process.returncode}")
                    try:
                        status, body = request(url + "/health")
                        break
                    except (OSError, urllib.error.URLError):
                        if time.monotonic() >= deadline:
                            raise RuntimeError("Timed out waiting for /health")
                        time.sleep(0.2)
                result["health"] = {"status": status, "body": body}
                if status != 200 or body != {"status": "ok"}:
                    raise RuntimeError("Unexpected health response")

                instruction = {"payer": "payer-a", "receiver": "receiver-b", "amountCents": 8000}
                for key in ("settlement", "repeat"):
                    status, body = request(url + "/settlements/benchmark-001", "PUT", instruction)
                    result[key] = {"status": status, "body": body}
                    if status != 200 or body.get("status") != "settled":
                        raise RuntimeError(f"Unexpected {key} response")
                status, body = request(url + "/statement")
                result["statement"] = {"status": status, "body": body}
                if status != 200 or len(body) != 1 or body[0].get("amountCents") != 8000:
                    raise RuntimeError("Statement did not contain exactly one settlement of 8000 cents")
                result["success"] = True
            except Exception as error:
                result["error"] = str(error)
            finally:
                if process.poll() is None:
                    process.terminate()
                    try:
                        process.wait(timeout=5)
                    except subprocess.TimeoutExpired:
                        process.kill()
                        process.wait()
                result["exit_code_after_stop"] = process.returncode
                log.flush()
                log.seek(0)
                result["log_tail"] = log.read()[-6000:]
        return result


if __name__ == "__main__":
    if len(sys.argv) not in (4, 5):
        raise SystemExit("usage: check_participant.py DOTNET_ROOT FDD_EXECUTABLE AOT_EXECUTABLE [SELF_CONTAINED_EXECUTABLE]")
    results = {"framework_dependent": check(sys.argv[2], sys.argv[1]),
               "native_aot": check(sys.argv[3], sys.argv[1])}
    if len(sys.argv) == 5:
        results["self_contained"] = check(sys.argv[4], sys.argv[1])
    print(json.dumps(results, indent=2, ensure_ascii=False))
    raise SystemExit(0 if all(item["success"] for item in results.values()) else 1)
