"""Observe independent broker redelivery and recheck PSP and counterparty after the ACK."""
import json
import os
import re
import subprocess
import time
import uuid
from urllib.request import urlopen


def get(base, route):
    with urlopen(os.environ[base] + route, timeout=5) as response:
        return json.load(response)


def test_post_commit_nack_redelivers_same_event_with_one_debit():
    deadline = time.monotonic() + 45
    confirmed = set()
    while time.monotonic() < deadline:
        lines = subprocess.check_output(["docker", "compose", "logs", "--no-color", "worker"], text=True)
        nacks = set(re.findall(r"PIX_LAB_NACK ([0-9a-fA-F-]{36})", lines))
        replays = set(re.findall(r"PIX_LAB_REDELIVERY ([0-9a-fA-F-]{36})", lines))
        confirmed = nacks & replays
        if confirmed:
            break
        time.sleep(.5)
    assert confirmed, "No broker-confirmed redelivery of a previously NACKed event"
    for marker in sorted(confirmed):
        event = uuid.UUID(marker)
        sql = f"""SET NOCOUNT ON;
          SELECT CAST((SELECT CONVERT(varchar(36),p.PaymentId) AS paymentId, p.EndToEndId AS endToEndId, p.Pagador AS payer,
                 (SELECT COUNT(*) FROM dbo.Ledger l WHERE l.PaymentId=p.PaymentId AND l.Kind='debito') AS entries
          FROM dbo.Outbox o JOIN dbo.Payments p ON p.PaymentId=o.PaymentId
          WHERE o.EventId='{event}' AND p.Recebedor='lab-redelivery' FOR JSON PATH, WITHOUT_ARRAY_WRAPPER) AS varchar(2000))"""
        row = json.loads(subprocess.check_output(
            ["docker", "compose", "exec", "-T", "sql", "sh", "-c",
             'SQLCMDPASSWORD="$MSSQL_SA_PASSWORD" exec /opt/mssql-tools18/bin/sqlcmd -C -S localhost -U sa -d Pix -b -h -1 -W -w 3000 -Q "$1"',
             "sh", sql], text=True))
        assert row["entries"] == 1
        account = get("PIX_PSP_URL", "/contas/" + row["payer"])
        assert account["disponivelCentavos"] == 2000
        assert account["reservadoCentavos"] == 0
        assert account["debitadoCentavos"] == 8000
        entries = [item for item in get("PIX_PARTICIPANT_URL", "/extrato") if item["endToEndId"] == row["endToEndId"]]
        assert len(entries) == 1 and entries[0]["valorCentavos"] == 8000
        print(json.dumps({"eventId": str(event), "paymentId": row["paymentId"], "endToEndId": row["endToEndId"],
                          "externalEntries": len(entries), "localDebits": row["entries"], "account": account}))
