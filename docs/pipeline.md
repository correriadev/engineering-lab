# Studying CI and continuous delivery with Pix

The delivery unit consists of the PSP, worker and simulated participant. GitHub Actions distinguishes three kinds of evidence: suite results on a PR, provenance of a published image, and the financial outcome observed after promoting those images. Each answers a different question.

| Exercise | How to observe it |
|---|---|
| Fast feedback | In a PR, follow service-independent xUnit projects while other runners prepare SQL Server, Redis and RabbitMQ. Compare suite times in the summary. |
| Diagnosis | In a study PR, change a balance expectation to cause a regression. Inspect the first failed test, aggregate check and attachments. Revert the defect before merging. |
| Version change | The rehearsal in `scripts/upgrade/` starts from an earlier Pix revision. The worker crashes after external settlement and before ACK. The candidate must recover the payment. Another payment starts on the candidate and finishes on the previous version with the database already migrated. |
| Recovery under load | CI includes the short exercise in consolidated Allure. The operations workflow also runs it independently and publishes its own Allure; scheduled and manual runs use sustained load. |
| Immutable promotion | After CI passes for a push to main, release publishes the three images to GHCR and verifies provenance for each digest. Ephemeral staging reruns the .NET suites, Bruno, broker redelivery and process recovery against those exact images before promotion. See the manifest, sanitized results and promotion evidence in the run artifact. |
| Protecting main | The versioned ruleset requires a PR, the overall gate and release contract. Activation is administrative in Settings → Rules → Rulesets. For individual work, the policy permits zero human approvals. |

## Measure the effect of a change

Run `python scripts/metrics/pr_latency.py --limit 30` to query PR runs through the GitHub API. Time starts when the run is created, includes queueing and ends at the last executed job. First failure uses the end of the first step that failed. Cancellations and reruns are excluded and counted separately. The tool uses a rank-based percentile and returns null when observations are missing. For a private repository, provide a read-only token via GH_TOKEN.

Before splitting into jobs, the first four completed PR runs had a median duration of 185 s and p95 of 258 s. Two failed, with first diagnosis at 65 s and 163 s. This small sample makes the measurement reproducible. When comparing periods, also record total runner minutes: parallelism can speed feedback while increasing cost.

## Read a delivery failure

The upgrade and rollback rehearsal and the operations exercise record their actual results in Allure, attaching JSON when evidence exists. A process failure or missing JSON does not become a green result. The PR also validates the release flow with digests from a disposable local registry.

A red CI blocks delivery of the commit. An attestation failure or digest mismatch should stop promotion before staging starts. A candidate image may exist in the registry even when promotion fails. The promoted manifest identifies the three images accepted together. For rollback, point back to known digests and verify compatibility of pending events and schema. The v1/v2 rehearsal uses its own educational infrastructure and migration.
