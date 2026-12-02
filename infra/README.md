# Local Pix, CI and the sidecar experiment

The application starts with Docker Compose, using SQL Server Developer on Linux x86-64, RabbitMQ, Redis, the PSP API, worker and a participant with SQLite on a separate volume. Reserve memory for SQL Server and the other containers. Host validation commands use Bash, the .NET 10 SDK, PowerShell, Node 22 and Python 3.12.

## Run the stack

At the root, choose local credentials and keep the values in the environment while reusing volumes. For a new disposable stack, use:

```bash
export PIX_SQL_PASSWORD="Aa2!$(openssl rand -hex 18)"
export PIX_BROKER_PASSWORD="$(openssl rand -hex 24)"
export PIX_AUTH_SECRET="$(openssl rand -hex 32)"
export PIX_SQL_CONNECTION="Server=localhost,1433;Database=Pix;User Id=sa;Password=$PIX_SQL_PASSWORD;Encrypt=True;TrustServerCertificate=True"
export PIX_PSP_URL=http://127.0.0.1:5100
export PIX_PARTICIPANT_URL=http://127.0.0.1:5101
export PIX_REDIS=127.0.0.1:6379
docker compose up -d --build
scripts/ci/wait-http.sh "$PIX_PSP_URL/health/ready" "$PIX_PARTICIPANT_URL/health"
```

Open the solution in the IDE. Projects in `tests/` are suites discovered by Test Explorer. To prepare the browser suite and reproduce the automated run on Linux:

```bash
dotnet build engineering-lab.sln -c Release
pwsh tests/Pix.Sample.Tests/bin/Release/net10.0/playwright.ps1 install --with-deps chromium
scripts/ci/test-dotnet.sh
```

Open `contracts/bruno` in Bruno and select the Local environment. Generate a synthetic token with `python scripts/ci/lab_token.py account-b` and enter it in the environment's `labPayerToken` variable. CI pins `@usebruno/cli@2.12.0`. To generate a report for each request, from the root with `bru` on PATH:

```bash
root="$PWD"
token="$(python scripts/ci/lab_token.py account-b)"
(cd contracts/bruno && bru run --env Local --env-var "labPayerToken=$token" --reporter-junit "$root/artifacts/raw/bruno.xml")
python -m pip install 'pytest==8.4.2'
python -m pytest -q scripts/ci/test_redelivery.py --junitxml=artifacts/raw/redelivery.xml -o junit_logging=all
```

The last case uses the same stack as the redelivery journey. It requires both observations of the same eventId, a NACK after commit and an ACK of a delivery marked as redelivered by RabbitMQ. After that ACK, it reads the SQL ledger, balance through the PSP and the participant's independent statement.

For returns, the PSP verifies the signed token and uses its `sub` as the receiver's identity; the `X-Receiver-Account` header does not identify the requester. The key and issuer in this exercise are synthetic and shared locally: integrate a real identity provider before using this idea outside the lab. Without a valid key of at least 32 bytes, the endpoint rejects tokens.

## Read Allure

```bash
mkdir -p artifacts/history
npm ci --prefix scripts/ci/reporting
python scripts/ci/sanitize_evidence.py artifacts/raw artifacts/results
python scripts/ci/allure_results.py artifacts/results artifacts/allure-results --browser-artifacts artifacts/browser-evidence --catalogue . --coverage artifacts/catalogue-coverage.json
node scripts/ci/reporting/node_modules/allure/cli.js generate artifacts/allure-results --config scripts/ci/allure.config.mjs --output artifacts/allure-report --clean
python -m http.server 8765 --bind 127.0.0.1 --directory artifacts/allure-report
```

Open http://localhost:8765. The converter reads real TRX and JUnit files, retains results and failure details, and attaches test output after removing credentials. For each lesson, it associates class and method with the entry and displays module, hypothesis and counterexample. In an Allure browser test, the “Payer screen” attachment shows the receipt or screen at failure. Recovery, redelivery, sidecar, upgrade and operational outage tests attach JSON observations when the experiment produces evidence. On success, CI compares hashes of these attachments with the files delivered to `allure-report/data/attachments/`. CI compares all 192 manifest entries with methods actually observed and retains the gaps report. In GitHub Actions the **Pix · build, tests and contracts** job checks each suite and preserves the report associated with the SHA. History from up to 30 main runs is transferred through artifacts from earlier workflows. Configure this check name as required when protecting main.

## Restart the collector during a payment

With the Compose stack running and the variables above set, install kind v0.29.0, kubectl and pytest. Run `scripts/ci/kind-sidecar.sh`. The script uses only the context of a new disposable cluster, connects the node to the Compose network and loads the PSP image built by Compose. It creates two API replicas; each Pod receives a telemetry sidecar that samples HTTP status and latency for `/health`.

The test restarts only one Pod's collector, pauses sampling, settles a Pix through that same Pod's API and counts the movement in the independent statement. It then resumes sampling and attaches gap duration, payment ID and restart counters to `artifacts/raw/sidecar.xml`. The cluster is removed on completion. In PRs, the job selects this rehearsal when the corresponding topology changes. Every push to main, scheduled run and manual run also exercises the kind profile.

Use `docker compose stop` to stop the lab while preserving data; a subsequent start with the same credentials reuses the volumes.

## Storage fencing

The `SqlFencingTests` case in `Pix.Integration.Tests` uses a disposable database per fixture, two independent SQL sessions and a persisted logical clock. A acquires the first token and pauses. At the expiry boundary, B takes over and writes checkpoint 201. When A resumes, it tries to write 102. SQL checks the token under a lock in the same write operation and preserves 201. An unguarded control write accepts the stale value. Finally A becomes owner again, but its first epoch remains invalid. The report records epochs and control values. This lesson's tables exist exclusively in the fixture's disposable database.

### Main integration rule

The definition in [.github/rulesets/main.json](../.github/rulesets/main.json) requires the **Pix · build, tests and contracts** and **Pix · release contract** checks on PRs against `main`. The policy is designed for individual study, with zero required human approvals. GitHub enforces administrative rules registered in repository settings. An administrator can import the JSON under **Settings → Rules → Rulesets → New ruleset → Import a ruleset** and check the same check name in the active rule.
