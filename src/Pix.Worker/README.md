# Delivery, reconciliation and redrive

The PSP writes the reservation and outbox in the same SQL transaction. The relay publishes a persistent envelope to a durable queue, waits for broker confirmation, then marks the outbox row. A crash between those last steps can produce two publications. The consumer checks the eventId-to-paymentId link in the outbox and acknowledges receipt only after local commit. Uniqueness of the ledger entry per payment and the Inbox record protect the local financial effect.

The participant maintains its own SQLite statement and requires a stable external identity. When the response is lost, the reservation remains in reconciliation. The worker queries the participant by the same endToEndId. A 404 permits repeating PUT with the same identity. A temporarily unavailable response, mismatched fields or inconclusive content keeps the operation pending. Durable deduplication of that identifier and lookup of the persisted result are simulator assumptions. Delivery permits duplicates. A prolonged external outage can also extend the pending state.

### Query budget

Each round makes one GET. Only a 404 permits an additional PUT with the same identity. Both calls share a five-second deadline. When the participant runs an older release, the worker can make a second GET and PUT against its legacy route within the same deadline. The reconciler competes in SQL for a per-payment window at intervals of 1, 2, 4, 8, 16 and then 30 seconds. The next time survives process failure. Pending records remain available for late reconciliation. The rate limit is per payment; size the aggregate budget separately when comparing loads.

## Process crash proofs

After the suites sharing Compose, `scripts/ci/test_process_recovery.py` stops the worker and starts a Pix. It checks the reservation and unpublished outbox row and then restarts the process. In the second case, the test isolates an instance with `Worker__PauseAfterParticipantFor`, waits for participant confirmation and stops the instance with SIGKILL. The regular worker recovers the broker delivery. The test compares eventId, ledger entry and settlement in the participant's statement. The durability scope is process restart with stack volumes preserved.

## Redrive

The consumer sends malformed, incompatible or invalidly associated envelopes to `pix.liquidacoes.dlq`. The relay derives the AMQP MessageId from eventId. After diagnosing the message and restoring the consumption condition, republish the lab event with its original identity.

```sh
docker compose run --rm worker --redrive <eventId>
```

The command retrieves paymentId directly from the outbox and rebuilds the supported envelope. It removes the DLQ copy only after confirmation of republication. A crash in this window may produce another delivery. Other messages return to the queue when the connection closes. The process logs `PIX_LAB_REDRIVE` with eventId and paymentId. Exit code 2 indicates lack of reliable identification or a corresponding outbox record; 3 indicates the sought copy was unavailable in the DLQ. A message without the original MessageId requires investigation. Redrive requires outbox retention.

## Automated rehearsal

In `Pix.Integration.Tests/BrokerRedriveTests`, a fixture-specific queue receives an envelope contradicting the real outbox. The test confirms no settlement, verifies retention after invalid redrive, repairs the envelope, observes the ACK of a redelivery and compares the debit with the participant statement. The connection uses Compose RabbitMQ, the test SQL instance and the lab HTTP participant. The test creates and removes its database and queues.

## Correlation from initiation to reconciliation

The PSP writes the W3C `traceparent` of its HTTP activity to the outbox in the payment commit. An idempotent repeat finds the original row and retains that context. The relay creates the `pix.publish` producer span and carries its context in the AMQP `traceparent` header. The v1 JSON envelope remains compatible with already recorded messages.

Each delivery opens a `pix.consume` span. Redelivery has the same producer span as parent and a new consumer span ID. .NET `HttpClient` propagates that context in the real settlement call. A later reconciler query creates `pix.reconcile` with the original outbox context. Thus polling stays in the same trace even after worker restart. Redrive creates a new producer span from the outbox.

Causality of each publication in this flow is represented by a parent–child relationship. The lab processes one event per delivery. Polls have the durable acceptance as parent, so the trace does not claim a direct link to the last consumer attempt. Old rows and messages without valid context remain processable and can start independent traces.

`PIX_TRACE` logs show stage, trace, span, parent and redelivery indicator. The simulator exposes `GET /lab/traces/{traceId}` to inspect GET or PUT attempts it received. This journal contains only method and W3C identifiers, retains the latest 4,096 observations in memory and resets on process restart. The persisted financial statement remains available as independent evidence.

The distribution test exercises the worker client against Kestrel using the real participant with a lost response. The integration test inspects the header of a real RabbitMQ publication and its redelivery. The R$80 E2E connects correlation evidence to the single record on both sides of the transfer.
