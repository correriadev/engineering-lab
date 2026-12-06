#!/usr/bin/env python3
"""Measure a local, cached-image pod comparison; clean up only our namespace."""
import json
import os
import random
import re
import select
import statistics
import subprocess
import sys
import time
import urllib.request
import uuid
from datetime import datetime, timezone
from pathlib import Path


HERE = Path(__file__).resolve().parent
EVIDENCE = Path(os.environ.get("POD_START_OUTPUT", HERE / "evidence" / "pod-start.json"))
CONTEXT = "rancher-desktop"
NAMESPACE = "codex-pod-start-" + uuid.uuid4().hex[:10]
IMAGES = {"net": "codex-pod-start-net:local", "zero": "codex-pod-start-zero:local"}
RESULT = {"context": CONTEXT, "namespace": NAMESPACE, "images": IMAGES,
          "started_utc": datetime.now(timezone.utc).isoformat(), "quality": {},
          "warmups": [], "samples": [], "errors": [], "complete": False}


def save():
    EVIDENCE.parent.mkdir(parents=True, exist_ok=True)
    EVIDENCE.write_text(json.dumps(RESULT, indent=2) + "\n")


def kube(args, input_data=None, timeout=60, check=True):
    command = ["kubectl", "--context", CONTEXT] + args
    p = subprocess.run(command, input=input_data, text=True, capture_output=True, timeout=timeout)
    if check and p.returncode:
        raise RuntimeError(f"{command} failed ({p.returncode}): {p.stderr.strip()} {p.stdout.strip()}")
    return p


def pod_manifest(name, arm):
    return {"apiVersion": "v1", "kind": "Pod", "metadata": {"name": name, "namespace": NAMESPACE},
            "spec": {"restartPolicy": "Never", "terminationGracePeriodSeconds": 0,
                     "containers": [{"name": "server", "image": IMAGES[arm],
                                     "imagePullPolicy": "IfNotPresent",
                                     "ports": [{"containerPort": 8080}],
                                     "resources": {"requests": {"cpu": "50m", "memory": "64Mi"}},
                                     "readinessProbe": {"httpGet": {"path": "/health", "port": 8080},
                                                        "periodSeconds": 1, "timeoutSeconds": 1}}]}}


def start_pod(name, arm):
    result = {"name": name, "arm": arm}
    started = time.monotonic_ns()
    kube(["create", "-f", "-"], json.dumps(pod_manifest(name, arm)))
    created = time.monotonic_ns()
    kube(["-n", NAMESPACE, "wait", "--for=condition=Ready", "pod/" + name, "--timeout=45s"], timeout=50)
    ready = time.monotonic_ns()
    pod = json.loads(kube(["-n", NAMESPACE, "get", "pod", name, "-o", "json"]).stdout)
    statuses = pod.get("status", {}).get("containerStatuses", [])
    result.update({"elapsed_seconds": (ready - started) / 1e9,
                   "create_command_seconds": (created - started) / 1e9,
                   "metadata": {k: pod["metadata"].get(k) for k in ("name", "uid", "creationTimestamp")},
                   "conditions": pod.get("status", {}).get("conditions", []),
                   "container_statuses": statuses, "node": pod["spec"].get("nodeName")})
    if len(statuses) != 1 or not statuses[0].get("ready") or statuses[0].get("restartCount") != 0:
        raise RuntimeError("Pod failed quality floor: " + json.dumps(result))
    return result


def validate_http(name):
    command = ["kubectl", "--context", CONTEXT, "-n", NAMESPACE, "port-forward", "pod/" + name,
               ":8080", "--address", "127.0.0.1"]
    process = subprocess.Popen(command, stdout=subprocess.PIPE, stderr=subprocess.STDOUT,
                               text=True, bufsize=1)
    try:
        assert process.stdout is not None
        readable, _, _ = select.select([process.stdout], [], [], 15)
        if not readable:
            raise RuntimeError("Timed out establishing port-forward")
        line = process.stdout.readline().strip()
        match = re.search(r"127\.0\.0\.1:(\d+) -> 8080", line)
        if not match:
            raise RuntimeError("Unexpected port-forward result: " + line)
        opener = urllib.request.build_opener(urllib.request.ProxyHandler({}))
        with opener.open("http://127.0.0.1:" + match.group(1) + "/health", timeout=10) as response:
            status = response.status
            body = response.read().decode("utf-8")
        result = {"status": status, "body": body}
        if status != 200 or body != '{"status":"ok"}':
            raise RuntimeError("Unexpected HTTP result: " + json.dumps(result))
        return result
    finally:
        process.terminate()
        try:
            process.wait(timeout=5)
        except subprocess.TimeoutExpired:
            process.kill()
            process.wait(timeout=5)


def delete_pod(name):
    kube(["-n", NAMESPACE, "delete", "pod", name, "--wait=true", "--timeout=45s"], timeout=50)


def summarize():
    by_pair = {}
    for sample in RESULT["samples"]:
        by_pair.setdefault(sample["pair"], {})[sample["arm"]] = sample["elapsed_seconds"]
    differences = [by_pair[i]["net"] - by_pair[i]["zero"] for i in range(20)]
    rng = random.Random(20261204)
    bootstrap = sorted(statistics.median(rng.choices(differences, k=len(differences))) for _ in range(10000))
    low, high = bootstrap[249], bootstrap[9749]
    if low > .25:
        verdict = "melhor"
    elif high < -.25:
        verdict = "pior"
    elif low >= -.25 and high <= .25:
        verdict = "equivalente dentro do limiar ilustrativo"
    else:
        verdict = "inconclusivo"
    arms = {}
    for arm in IMAGES:
        values = [s["elapsed_seconds"] for s in RESULT["samples"] if s["arm"] == arm]
        arms[arm] = {"n": len(values), "median_seconds": statistics.median(values),
                     "minimum_seconds": min(values), "maximum_seconds": max(values)}
    RESULT["summary"] = {"arms": arms, "paired_differences_seconds": differences,
                         "median_paired_difference_seconds": statistics.median(differences),
                         "bootstrap_95_percentile_interval_seconds": [low, high],
                         "verdict": verdict, "bootstrap_replicates": 10000, "seed": 20261204}


def main():
    save()
    namespace_created = False
    try:
        current = kube(["config", "current-context"]).stdout.strip()
        if current != CONTEXT:
            raise RuntimeError("Current context is not rancher-desktop: " + current)
        kube(["create", "namespace", NAMESPACE])
        namespace_created = True
        for arm in IMAGES:
            name = "quality-" + arm
            result = start_pod(name, arm)
            RESULT["quality"][arm] = {"pod": result, "http": validate_http(name)}
            save()
            delete_pod(name)
            print("Quality passed:", arm, flush=True)
        for arm in IMAGES:
            name = "warmup-" + arm
            RESULT["warmups"].append(start_pod(name, arm))
            save()
            delete_pod(name)
        for pair in range(20):
            for arm in (["net", "zero"] if pair % 2 == 0 else ["zero", "net"]):
                name = f"sample-{pair:02d}-{arm}"
                sample = start_pod(name, arm)
                sample["pair"] = pair
                RESULT["samples"].append(sample)
                save()
                print(f"Pair {pair + 1}/20 {arm}: {sample['elapsed_seconds']:.3f}s", flush=True)
                delete_pod(name)
        summarize()
        RESULT["complete"] = True
    except Exception as exc:
        RESULT["errors"].append(repr(exc))
        print("Measurement stopped:", exc, file=sys.stderr, flush=True)
        raise
    finally:
        RESULT["finished_utc"] = datetime.now(timezone.utc).isoformat()
        save()
        if namespace_created:
            deletion = kube(["delete", "namespace", NAMESPACE, "--wait=false"], timeout=30, check=False)
            RESULT["namespace_deletion"] = {"returncode": deletion.returncode,
                                            "stdout": deletion.stdout, "stderr": deletion.stderr}
            save()


if __name__ == "__main__":
    main()
