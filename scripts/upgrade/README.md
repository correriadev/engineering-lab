# Upgrade and rollback rehearsal

Run `bash scripts/upgrade/smoke.sh` from the repository root with Docker, Docker Compose, Git, and Python 3. The published commit `b8c09a1bd25ea2476658002e7f5e58f6c52542b0` must be present in the clone; `PIX_UPGRADE_BASE_REF` can select another compatible commit. The rehearsal uses its own disposable Compose project, ports, and volumes and removes them on completion. Baseline images come from `git archive`; candidate images are built from the checkout by default, including uncommitted changes.

To rehearse already published candidate images, supply all three variables `PIX_PSP_IMAGE`, `PIX_WORKER_IMAGE`, and `PIX_PARTICIPANT_IMAGE`, each with an immutable reference ending in `@sha256:<digest>`. The candidate is not rebuilt in that case. The runner must be able to access the images. The baseline is still built from the specified commit.

The old PSP creates an R$80 Pix payment while the worker is stopped. The old worker publishes the v1 envelope and is killed after external settlement but before acknowledging delivery to the broker or recording the local debit. The demonstration migration `002_additive.sql` adds a nullable column and is applied twice. The candidate must receive the same redelivered message and complete the payment.

The candidate worker is then stopped and the candidate PSP creates another Pix payment, preserving the reservation and unpublished event. The previous images resume against the same migrated database; the previous PSP must recognize the idempotent request and the previous worker must publish and complete the pending payment with the same event identity. Finally, the previous version creates and settles a third Pix payment after rollback. The rehearsal compares the SQL ledger and the independent SQLite statement on both sides of the rollback.

The migration is **exclusive to this experiment**: the application does not run it automatically and it does not change the schema version announced for normal releases. It demonstrates compatibility for the specific change tested, and does not guarantee compatibility of future migrations, other contracts, or rollbacks requiring data removal.

Only after all checks pass does the rehearsal write `artifacts/upgrade/evidence.json` with synthetic identifiers, observed states, and image references. An error ends the process with a nonzero exit code; absence of the file means there is no evidence of success for that run.
