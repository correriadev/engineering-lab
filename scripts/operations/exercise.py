"""Measured synthetic load through the real Compose stack; stdlib only."""
import json
import math
import os
import statistics
import subprocess
import time
import uuid
from collections import Counter
from pathlib import Path
from urllib.request import Request, urlopen

PROFILE = os.environ.get("OPS_PROFILE", "prolonged")
if PROFILE not in {"smoke", "prolonged"}:
    raise SystemExit("Unknown OPS_PROFILE")
DURATION, COUNT = (12, 12) if PROFILE == "smoke" else (120, 120)
RECOVERY_LIMIT = 180
PREFIX = "ops-" + uuid.uuid4().hex[:12]
REPORT = Path("artifacts/operations/evidence.json")
report = {"profile": PROFILE, "outage_target_seconds": DURATION, "requested_payments": COUNT,
          "measurements": [], "reconciliation": [], "result": "failed"}


def compose(*args):
    return subprocess.check_output(["docker", "compose", *args], text=True, timeout=75).strip()


def sql(statement):
    return compose("exec", "-T", "sql", "sh", "-c",
                   'SQLCMDPASSWORD="$MSSQL_SA_PASSWORD" exec /opt/mssql-tools18/bin/sqlcmd -C -S localhost '
                   '-U sa -d Pix -b -w 65535 -y 0 -Q "$1"', "sh", "SET NOCOUNT ON; " + statement)


def query(statement):
    # sqlcmd forbids suppressing headings with -h when -y 0 is used. The
    # latter preserves long JSON results; skip its heading and separator.
    output = sql(statement)
    lines = output.splitlines()
    for index, line in enumerate(lines):
        stripped = line.lstrip()
        if stripped.startswith(("{", "[")):
            # sqlcmd can wrap or split long JSON across output lines.
            return json.loads("".join(part.strip() for part in lines[index:]))
    raise ValueError("SQL JSON result missing")


def http(base, route, payload=None, headers=None):
    request = Request(os.environ[base] + route,
                      data=json.dumps(payload).encode() if payload is not None else None,
                      headers={"Content-Type": "application/json", **(headers or {})})
    with urlopen(request, timeout=10) as response:
        return json.load(response)


def snapshot(phase, start):
    data = query("SELECT COUNT(*) AS backlog, "
                 "COALESCE(DATEDIFF_BIG(millisecond,MIN(o.CreatedAt),SYSUTCDATETIME()),0) AS oldest_ms "
                 "FROM dbo.Outbox o JOIN dbo.Payments p ON p.PaymentId=o.PaymentId "
                 f"WHERE p.Pagador LIKE '{PREFIX}%' AND o.PublishedAt IS NULL FOR JSON PATH, WITHOUT_ARRAY_WRAPPER")
    data.update(phase=phase, elapsed_seconds=round(time.monotonic() - start, 3))
    report["measurements"].append(data)
    return data


def execute():
    # SQL identifiers are generated here, never taken from the network or an input.
    accounts = [f"{PREFIX}-{i:04d}" for i in range(COUNT)]
    sql("INSERT dbo.Accounts(AccountId,AvailableCents) VALUES " + ",".join(f"('{a}',10000)" for a in accounts))
    compose("stop", "worker")
    started = time.monotonic()
    latencies, submitted = [], []
    errors = 0
    last_sample = 0.0
    try:
        # Uniform arrival rate, with the worker absent for the entire interval.
        for i, payer in enumerate(accounts):
            time.sleep(max(0, started + i * DURATION / COUNT - time.monotonic()))
            begin = time.monotonic()
            try:
                reply = http("PIX_PSP_URL", "/pix/payments",
                             {"payer": payer, "receiver": PREFIX + "-receiver", "amountCents": 8000},
                             {"X-Client-Id": payer, "Idempotency-Key": uuid.uuid4().hex})
                submitted.append({"payer": payer, "paymentId": str(uuid.UUID(reply["paymentId"])),
                                  "endToEndId": reply["endToEndId"]})
            except Exception:
                errors += 1
            latencies.append((time.monotonic() - begin) * 1000)
            if time.monotonic() - last_sample >= 5:
                snapshot("outage", started)
                last_sample = time.monotonic()
        time.sleep(max(0, started + DURATION - time.monotonic()))
        before = snapshot("outage_end", started)
        report["outage_observed_seconds"] = round(time.monotonic() - started, 3)
        report["request_errors"] = errors
        report["accepted"] = len(submitted)
        report["acceptance_rate_per_second"] = round(len(submitted) / report["outage_observed_seconds"], 3)
        report["request_latency_p95_ms"] = round(sorted(latencies)[math.ceil(.95 * len(latencies)) - 1], 3)
        report["request_latency_median_ms"] = round(statistics.median(latencies), 3)
        if errors or len(submitted) != COUNT or before["backlog"] != COUNT or before["oldest_ms"] <= 0:
            raise AssertionError("Submission or outage backlog invariant failed")
        if http("PIX_PARTICIPANT_URL", "/statement"):
            raise AssertionError("External effects appeared during worker outage")
    finally:
        recovery_started = time.monotonic()
        compose("start", "worker")
    deadline = recovery_started + RECOVERY_LIMIT
    while True:
        snapshot("recovery", recovery_started)
        pending = query("SELECT COUNT(*) AS n FROM dbo.Payments "
                        f"WHERE Pagador LIKE '{PREFIX}%' AND Status <> 'liquidado' FOR JSON PATH, WITHOUT_ARRAY_WRAPPER")
        if report["measurements"][-1]["backlog"] == 0 and pending["n"] == 0:
            break
        if time.monotonic() >= deadline:
            raise AssertionError("Recovery timeout")
        time.sleep(2)
    report["recovery_seconds"] = round(time.monotonic() - recovery_started, 3)
    report["recovery_settlement_rate_per_second"] = round(COUNT / max(report["recovery_seconds"], .001), 3)
    rows = query("SELECT CONVERT(varchar(36),p.PaymentId) AS paymentId,p.EndToEndId AS endToEndId, "
                 "p.Pagador AS payer,CASE p.Status WHEN 'liquidado' THEN 'settled' ELSE p.Status END AS status,a.AvailableCents AS availableCents, "
                 "a.ReservedCents AS reservedCents, "
                 "(SELECT COUNT(*) FROM dbo.Ledger l WHERE l.PaymentId=p.PaymentId AND l.Kind='debito') AS debitCount, "
                 "(SELECT COALESCE(SUM(l.AmountCents),0) FROM dbo.Ledger l WHERE l.PaymentId=p.PaymentId AND l.Kind='debito') AS debitCents "
                 "FROM dbo.Payments p JOIN dbo.Accounts a ON a.AccountId=p.Pagador "
                 f"WHERE p.Pagador LIKE '{PREFIX}%' FOR JSON PATH")
    external = http("PIX_PARTICIPANT_URL", "/statement")
    counts = Counter(e["endToEndId"] for e in external)
    by_id = {e["endToEndId"]: e for e in external}
    expected = {p["paymentId"].lower(): p for p in submitted}
    report["external_total"] = len(external)
    report["local_payment_total"] = len(rows)
    for row in rows:
        original = expected.pop(row["paymentId"].lower(), {})
        entry = by_id.get(row["endToEndId"], {})
        row["externalCount"] = counts[row["endToEndId"]]
        row["externalCents"] = entry.get("amountCents")
        row["externalStatus"] = entry.get("status")
        row["externalPayer"] = entry.get("payer")
        row["externalReceiver"] = entry.get("receiver")
        row["matched"] = (row["endToEndId"] == original.get("endToEndId") and row["payer"] == original.get("payer")
                          and row["status"] == "settled" and row["availableCents"] == 2000
                          and row["reservedCents"] == 0 and row["debitCount"] == 1 and row["debitCents"] == 8000
                          and row["externalCount"] == 1 and row["externalCents"] == 8000
                          and row["externalStatus"] == "settled" and row["externalPayer"] == row["payer"]
                          and row["externalReceiver"] == PREFIX + "-receiver")
        report["reconciliation"].append(row)
    report["missing_payments"] = list(expected.values())
    assert len(rows) == COUNT and len(external) == COUNT and not expected and all(row["matched"] for row in report["reconciliation"]), "Reconciliation mismatch"
    report["result"] = "passed"


def main():
    try:
        execute()
    except Exception as error:
        # Exception details can include connection strings or response bodies.
        report["failure_type"] = type(error).__name__
    finally:
        REPORT.parent.mkdir(parents=True, exist_ok=True)
        REPORT.write_text(json.dumps(report, indent=2) + "\n")
    print(json.dumps({"result": report["result"], "profile": PROFILE, "evidence": str(REPORT)}))
    if report["result"] != "passed":
        raise SystemExit(1)


if __name__ == "__main__":
    main()
