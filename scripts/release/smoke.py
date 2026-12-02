#!/usr/bin/env python3
"""Exercise a payment against the running digest-pinned staging stack."""
import json
import subprocess
import time
import uuid
from pathlib import Path
from urllib.request import Request, urlopen


def request(base, path, body=None, headers=None):
    data = json.dumps(body).encode() if body is not None else None
    req = Request(base + path, data=data, headers={"Content-Type": "application/json", **(headers or {})})
    with urlopen(req, timeout=10) as response:
        return json.load(response)


psp = "http://127.0.0.1:5100"
participant = "http://127.0.0.1:5101"
key = uuid.uuid4().hex
body = {"pagador": "conta-b", "recebedor": "staging-" + key, "valorCentavos": 800}
headers = {"X-Client-Id": "release-staging", "Idempotency-Key": key}
first = request(psp, "/pix/pagamentos", body, headers)
second = request(psp, "/pix/pagamentos", body, headers)
assert first["paymentId"] == second["paymentId"] and first["endToEndId"] == second["endToEndId"]
deadline = time.monotonic() + 90
while time.monotonic() < deadline:
    state = request(psp, "/pix/pagamentos/" + first["paymentId"])
    if state["status"] == "liquidado":
        break
    time.sleep(1)
else:
    raise AssertionError("Payment did not settle")
schema_version = subprocess.check_output(
    ["docker", "compose", "exec", "-T", "sql", "sh", "-c",
     'SQLCMDPASSWORD="$MSSQL_SA_PASSWORD" exec /opt/mssql-tools18/bin/sqlcmd -C -S localhost '
     '-U sa -d Pix -b -h -1 -W -Q "SET NOCOUNT ON; SELECT MAX(Version) FROM dbo.PixSchemaVersion"'],
    text=True, timeout=15).strip()
assert schema_version == "1", f"Unexpected schema version: {schema_version}"
account = request(psp, "/contas/conta-b")
assert (account["disponivelCentavos"], account["reservadoCentavos"], account["debitadoCentavos"]) == (9200, 0, 800)
entries = [item for item in request(participant, "/extrato") if item["endToEndId"] == first["endToEndId"]]
assert len(entries) == 1 and entries[0]["valorCentavos"] == 800
Path("artifacts/release/staging.json").write_text(json.dumps({"paymentId": first["paymentId"],
    "endToEndId": first["endToEndId"], "status": state["status"], "externalEntries": len(entries),
    "account": account, "databaseSchemaVersion": int(schema_version)}, indent=2) + "\n", encoding="utf-8")
