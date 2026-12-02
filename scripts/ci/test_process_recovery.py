"""Run serially after other suites against the disposable Compose stack."""
import json
import os
import re
import subprocess
import time
import uuid
from urllib.request import Request, urlopen


def compose(*args):
    return subprocess.check_output(["docker", "compose", *args], text=True, timeout=75).strip()


def http(service, path, payload=None, headers=None):
    base = os.environ.get("PIX_" + service + "_URL",
                          "http://127.0.0.1:" + ("5100" if service == "PSP" else "5101"))
    request = Request(base + path, data=json.dumps(payload).encode() if payload is not None else None,
                      headers={"Content-Type": "application/json", **(headers or {})})
    with urlopen(request, timeout=8) as result:
        return json.load(result)


def sql(statement):
    return compose("exec", "-T", "sql", "sh", "-c",
                   'SQLCMDPASSWORD="$MSSQL_SA_PASSWORD" exec /opt/mssql-tools18/bin/sqlcmd -C -S localhost '
                   '-U sa -d Pix -b -h -1 -W -w 4000 -Q "$1"', "sh", "SET NOCOUNT ON; " + statement)


def wait_for(read, accept, why):
    deadline = time.monotonic() + 65
    last = None
    while time.monotonic() < deadline:
        last = read()
        if accept(last):
            return last
        time.sleep(.2)
    raise AssertionError(f"Waiting for {why}: {str(last)[-600:]}")


def initiate():
    key = uuid.uuid4().hex
    payer, receiver = "crash-a-" + key, "crash-b-" + key
    sql(f"INSERT dbo.Accounts(AccountId,AvailableCents) VALUES ('{payer}',10000)")
    reply = http("PSP", "/pix/payments", {"payer": payer, "receiver": receiver, "amountCents": 8000},
                 {"X-Client-Id": payer, "Idempotency-Key": key})
    return payer, receiver, str(uuid.UUID(reply["paymentId"])), reply["endToEndId"]


def durable_state(payment):
    return json.loads(sql(
        f"SELECT CAST((SELECT CONVERT(varchar(36),o.EventId) AS eventId, "
        f"IIF(o.PublishedAt IS NULL,0,1) AS published,"
        f"CASE p.Status WHEN 'aceito' THEN 'accepted' WHEN 'liquidado' THEN 'settled' ELSE p.Status END AS status,"
        f"(SELECT COUNT(*) FROM dbo.Ledger l WHERE l.PaymentId=p.PaymentId AND l.Kind='debito') AS localDebits "
        f"FROM dbo.Outbox o JOIN dbo.Payments p ON p.PaymentId=o.PaymentId WHERE p.PaymentId='{payment}' "
        f"FOR JSON PATH,WITHOUT_ARRAY_WRAPPER) AS varchar(2000))"))


def statement(external_id):
    return [row for row in http("PARTICIPANT", "/statement") if row["endToEndId"] == external_id]


def assert_reserve(payer):
    account = http("PSP", "/accounts/" + payer)
    assert (account["availableCents"], account["reservedCents"], account["debitedCents"]) == (2000, 8000, 0)


def assert_converged(payer, payment, external_id):
    wait_for(lambda: http("PSP", "/pix/payments/" + payment), lambda p: p["status"] == "settled", "PSP liquidation")
    result = wait_for(lambda: durable_state(payment), lambda s: s["published"] == 1 and s["localDebits"] == 1, "outbox and debit")
    account = http("PSP", "/accounts/" + payer)
    assert (account["availableCents"], account["reservedCents"], account["debitedCents"]) == (2000, 0, 8000)
    effects = statement(external_id)
    assert len(effects) == 1 and effects[0]["amountCents"] == 8000
    print(json.dumps({"paymentId": payment, "endToEndId": external_id, "eventId": result["eventId"],
                      "localDebits": result["localDebits"], "externalEntries": len(effects), "account": account}))


def test_committed_outbox_survives_absent_relay_then_publishes():
    compose("stop", "worker")
    try:
        payer, _, payment, external_id = initiate()
        initial = durable_state(payment)
        assert initial["published"] == 0 and initial["localDebits"] == 0 and initial["status"] == "accepted"
        assert_reserve(payer)
        assert statement(external_id) == []
        print(json.dumps({"boundary": "commit-before-publish", **initial}))
    finally:
        compose("start", "worker")
    assert_converged(payer, payment, external_id)


def test_worker_killed_after_external_commit_recovers_unacknowledged_delivery():
    # Only the one-off worker has the barrier. The regular worker is stopped before the POST.
    container = None
    compose("stop", "worker")
    try:
        payer, receiver, payment, external_id = initiate()
        container = compose("run", "-d", "--no-deps", "-e", "Worker__PauseAfterParticipantFor=" + receiver, "worker")
        assert re.fullmatch(r"[0-9a-f]{12,64}", container), container
        expected_event = durable_state(payment)["eventId"].lower()
        marker = "PIX_LAB_PAUSE_AFTER_EXTERNAL " + expected_event + " " + payment
        wait_for(lambda: subprocess.check_output(["docker", "logs", container], text=True, timeout=10).lower(),
                 lambda log: marker.lower() in log, "worker at post-participant barrier")
        entry = statement(external_id)
        assert len(entry) == 1 and entry[0]["amountCents"] == 8000
        before_kill = durable_state(payment)
        assert before_kill["status"] == "accepted" and before_kill["localDebits"] == 0
        assert_reserve(payer)
        subprocess.run(["docker", "kill", "--signal", "KILL", container], check=True, timeout=20)
        assert subprocess.check_output(["docker", "wait", container], text=True, timeout=20).strip() == "137"
        print(json.dumps({"boundary": "external-commit-before-ack", "exitCode": 137, **before_kill}))
    finally:
        try:
            if container and re.fullmatch(r"[0-9a-f]{12,64}", container):
                subprocess.run(["docker", "rm", "-f", container], check=True, timeout=20)
        finally:
            compose("start", "worker")
    wait_for(lambda: compose("logs", "--no-color", "worker").lower(),
             lambda logs: "pix_lab_redelivery " + expected_event in logs, "ACK of same broker-redelivered event")
    assert_converged(payer, payment, external_id)
