# Pix operations exercise

The workflow runs the `prolonged` profile on a schedule and via `workflow_dispatch`: the worker is stopped for at least 120 seconds while 120 synthetic payments are submitted at approximately one per second. For a PR that changes this workflow or files in this directory, the `smoke` profile uses 12 seconds and 12 payments to validate the exercise before merging. The PR uses only a read-only token and no environment credentials or secrets.

Each run uses a separate, disposable Compose project, ports, passwords, accounts, and volumes. The stopped worker includes the relay and consumer; the measured downtime applies to the **entire worker**, not the counterparty or broker. Age and backlog refer to unpublished Outbox events. Recovery time is measured from the attempt to start the worker until the Outbox is empty and all payments are settled, with a 180-second limit. Acceptance rate and p95 are measured by the HTTP client during downtime; settlement rate is the number settled divided by recovery time. These are not production targets or capacity benchmarks.

The `evidence.json` artifact contains samples, counts, timings, and a reconciliation row for each payment, including the PSP debit and balance and the effect on the independent statement. Identities are synthetic and unique to each run. Errors are recorded by type, without logs or response bodies. If the exercise fails before creating the evidence file, the workflow may not produce an artifact.

To rehearse locally with a recent Docker Compose and access to the required images:

```sh
OPS_PROFILE=smoke bash scripts/operations/run.sh
```

Without `OPS_PROFILE`, the prolonged profile runs. Normal completion, error, or interruption triggers removal of the project's containers, volumes, and images. The evidence file remains at `artifacts/operations/evidence.json`.
