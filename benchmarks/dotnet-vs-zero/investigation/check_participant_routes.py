#!/usr/bin/env python3
"""Compare selected original and AOT participant routes with isolated SQLite stores."""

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


def request(url, method="GET", data=None, headers=None):
    payload = None if data is None else json.dumps(data).encode()
    req = urllib.request.Request(url, data=payload, method=method, headers=headers or {})
    if payload is not None:
        req.add_header("Content-Type", "application/json")
    try:
        response = urllib.request.urlopen(req, timeout=3)
    except urllib.error.HTTPError as error:
        response = error
    with response:
        raw = response.read()
        return {"status": response.code, "body": json.loads(raw) if raw else None}


def scenario(executable, dotnet_root):
    with tempfile.TemporaryDirectory(prefix="pix-aot-routes-") as directory:
        with socket.socket() as sock:
            sock.bind(("127.0.0.1", 0))
            port = sock.getsockname()[1]
        url = f"http://127.0.0.1:{port}"
        env = dict(os.environ, DOTNET_ROOT=dotnet_root, ASPNETCORE_URLS=url,
                   ASPNETCORE_ENVIRONMENT="Production",
                   Participant__DbPath=str(Path(directory) / "participant.db"))
        cases = {}
        result = {"success": False, "cases": cases}
        with (Path(directory) / "app.log").open("w+") as log:
            process = subprocess.Popen([executable], cwd=directory, env=env,
                                       stdout=log, stderr=subprocess.STDOUT)
            try:
                deadline = time.monotonic() + 15
                while True:
                    if process.poll() is not None:
                        raise RuntimeError(f"Process exited before readiness: {process.returncode}")
                    try:
                        cases["health"] = request(url + "/health")
                        break
                    except (OSError, urllib.error.URLError):
                        if time.monotonic() >= deadline:
                            raise RuntimeError("Timed out waiting for health")
                        time.sleep(0.2)

                instruction = {"payer": "payer-a", "receiver": "receiver-b", "amountCents": 8000}
                cases["invalid_rule"] = request(url + "/lab/rules/receiver-b", "PUT", {"mode": "wrong"})
                cases["settle"] = request(url + "/settlements/case-1", "PUT", instruction)
                cases["repeat"] = request(url + "/settlements/case-1", "PUT", instruction)
                cases["conflict"] = request(url + "/settlements/case-1", "PUT", dict(instruction, amountCents=9000))
                cases["reject_rule"] = request(url + "/lab/rules/receiver-reject", "PUT", {"mode": "reject"})
                cases["rejected"] = request(url + "/settlements/case-2", "PUT", dict(instruction, receiver="receiver-reject"))
                cases["statement"] = request(url + "/statement")
                cases["legacy_statement"] = request(url + "/extrato")
                cases["legacy_lookup"] = request(url + "/liquidacoes/case-1")
                correlation = "00000000-0000-0000-0000-000000000001"
                cases["directory"] = request(url + "/directory/lab-key-b", headers={"X-Correlation-Id": correlation})
                cases["directory_count"] = request(url + "/lab/directory/queries/" + correlation)
                cases["legacy_directory"] = request(url + "/diretorio/lab-chave-b")
                cases["empty_traces"] = request(url + "/lab/traces/00000000000000000000000000000000")

                expected_status = {"health": 200, "invalid_rule": 400, "settle": 200,
                                   "repeat": 200, "conflict": 409, "reject_rule": 204,
                                   "rejected": 200, "statement": 200, "legacy_statement": 200,
                                   "legacy_lookup": 200, "directory": 200, "directory_count": 200,
                                   "legacy_directory": 200, "empty_traces": 200}
                if {key: cases[key]["status"] for key in expected_status} != expected_status:
                    raise RuntimeError("One or more HTTP statuses differ from the expected result")
                if cases["health"]["body"] != {"status": "ok"}:
                    raise RuntimeError("Unexpected health body")
                if cases["conflict"]["body"] != {"error": "identity_reused"}:
                    raise RuntimeError("Identity conflict was not reported")
                if cases["rejected"]["body"].get("status") != "rejected":
                    raise RuntimeError("Rejection was not recorded")
                statement = cases["statement"]["body"]
                if len(statement) != 1 or statement[0].get("amountCents") != 8000:
                    raise RuntimeError("Unexpected statement")
                if cases["directory_count"]["body"] != {"queries": 1} or cases["empty_traces"]["body"] != []:
                    raise RuntimeError("Unexpected diagnostic output")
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
                log.flush()
                log.seek(0)
                result["log_tail"] = log.read()[-8000:] if not result["success"] else ""
        return result


if __name__ == "__main__":
    if len(sys.argv) != 4:
        raise SystemExit("usage: check_participant_routes.py DOTNET_ROOT FDD_EXECUTABLE AOT_EXECUTABLE")
    baseline = scenario(sys.argv[2], sys.argv[1])
    candidate = scenario(sys.argv[3], sys.argv[1])
    matches = baseline["success"] and candidate["success"] and baseline["cases"] == candidate["cases"]
    print(json.dumps({"baseline": baseline, "native_aot": candidate,
                      "same_statuses_and_bodies": matches}, indent=2, ensure_ascii=False))
    raise SystemExit(0 if matches else 1)
