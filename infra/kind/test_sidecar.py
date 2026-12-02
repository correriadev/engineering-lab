"""Run via scripts/ci/kind-sidecar.sh after creating a two-replica deployment."""
import json
import os
import subprocess
import time
import urllib.request
import uuid


def kubectl(*args):
    return subprocess.check_output(
        ["kubectl", "--context", os.environ["PIX_KIND_CONTEXT"], *args], text=True
    ).strip()


def collector(*args):
    return kubectl("exec", os.environ["PIX_KIND_POD"], "-c", "collector", "--", *args)


def until(predicate, timeout=45):
    deadline = time.monotonic() + timeout
    while time.monotonic() < deadline:
        found = predicate()
        if found:
            return found
        time.sleep(.25)
    raise AssertionError(f"Condition did not converge in {timeout}s: {predicate.__name__}")


def rest(path, data=None):
    request = urllib.request.Request("http://localhost:15102" + path,
        data=json.dumps(data).encode() if data is not None else None,
        headers={"Content-Type": "application/json", "X-Client-Id": "sidecar",
                 "Idempotency-Key": str(uuid.uuid4())})
    with urllib.request.urlopen(request, timeout=5) as response:
        return json.load(response)


def pod_state():
    pod = json.loads(kubectl("get", "pod", os.environ["PIX_KIND_POD"], "-o", "json"))
    return (pod["metadata"]["uid"], pod["status"]["containerStatuses"][0]["restartCount"],
            pod["status"]["initContainerStatuses"][0]["restartCount"],
            pod["status"]["initContainerStatuses"][0]["ready"])


def samples():
    return [json.loads(s) for s in collector("cat", "/telemetry/samples.ndjson").splitlines()]


def test_restarting_collector_preserves_financial_effect_and_measures_telemetry_gap():
    pods = json.loads(kubectl("get", "pod", "-l", "app=pix-psp", "-o", "json"))["items"]
    assert len(pods) == 2
    for pod in pods:
        sidecars = pod["status"]["initContainerStatuses"]
        assert [item["name"] for item in sidecars if item["ready"]] == ["collector"]
    before = pod_state()
    until(lambda: any(item["status"] == 200 for item in samples()))
    collector("touch", "/telemetry/pause", "/telemetry/restart-once")
    until(lambda: (s := pod_state())[2] > before[2] and s[3])
    paused = samples()
    p = rest("/pix/pagamentos", {"pagador": "conta-a", "recebedor": "kind-sidecar", "valorCentavos": 1})
    until(lambda: rest(f"/pix/pagamentos/{p['paymentId']}")["status"] == "liquidado", timeout=90)
    with urllib.request.urlopen(os.environ["PIX_PARTICIPANT_URL"] + "/extrato", timeout=5) as response:
        matching = [row for row in json.load(response) if row["endToEndId"] == p["endToEndId"]]
    assert len(matching) == 1 and matching[0]["valorCentavos"] == 1
    assert len(samples()) == len(paused)
    collector("rm", "/telemetry/pause")
    until(lambda: len(samples()) > len(paused))
    after = pod_state()
    assert after[:2] == before[:2]
    data = samples()
    gap_ms = (data[len(paused)]["unixNs"] - paused[-1]["unixNs"]) / 1e6
    print(json.dumps({"paymentId": p["paymentId"], "endToEndId": p["endToEndId"],
                      "externalEntries": len(matching), "gapMs": gap_ms,
                      "sidecarRestarts": after[2] - before[2], "pspRestarts": after[1] - before[1]}))
