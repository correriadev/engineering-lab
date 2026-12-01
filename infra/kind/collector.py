"""Local sidecar: sample the Pix API over the pod loopback and persist synthetic health telemetry."""
import json
import os
import time
import urllib.error
import urllib.request
from pathlib import Path

state = Path("/telemetry")
while True:
    restart = state / "restart-once"
    if restart.exists():
        restart.unlink()
        os._exit(17)
    if not (state / "pause").exists():
        begin = time.monotonic()
        try:
            with urllib.request.urlopen("http://localhost:8080/health", timeout=1) as response:
                status = response.status
        except (OSError, urllib.error.URLError):
            status = 0
        sample = {"unixNs": time.time_ns(), "durationMs": round(1000 * (time.monotonic() - begin)),
                  "status": status}
        with (state / "samples.ndjson").open("a", encoding="utf-8") as stream:
            stream.write(json.dumps(sample) + "\n")
    time.sleep(.25)
