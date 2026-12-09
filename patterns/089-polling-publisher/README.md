# Polling Pub/Sub

## Pattern

Polling Pub/Sub uses a subscriber that checks an ordered source for new records after a stored cursor. By storing the cursor with the consumer's effect, the subscriber can resume without skipping work.

[Polling Consumer from Enterprise Integration Patterns](https://www.enterpriseintegrationpatterns.com/patterns/messaging/PollingConsumer.html)

## Use case

Use it for a ledger projection that reads settled payments from a database in bounded batches.

## How it works

```mermaid
flowchart LR
    accTitle: Polling Pub/Sub example
    N1["Read cursor"]
    N2["Fetch next eligible rows"]
    N3["Apply debit"]
    N4["Commit debit and cursor together"]
    N5["Resume from previous cursor"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N3 -->|failure before checkpoint| N5
```

## In this project

The test injects a failure before checkpointing. Reopening SQLite finds the prior cursor, and the subscriber resumes to a total of 8,400 cents before polling reports no further eligible records.

**Counterexample.** Advancing a checkpoint independently of its debit could skip the debit after a crash. Advancing it too late outside the same transaction can cause a reread.

**Scope.** The durable cursor and financial effect are in one SQLite database and one transaction.

[PollingPublisherAdvancesDurableCursorWithEffect](SettlementTests.cs) · [Ledger.cs](Ledger.cs)

## Tradeoffs

- **Benefit.** Polling is simple to operate when an ordered durable source already exists.
- **Cost.** Poll frequency trades database load against latency. Cursor ordering, batch limits, and atomic checkpointing need care.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project. The test creates its own temporary SQLite database.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/polling-publisher/) · [Transactional Outbox](../003-outbox/README.md) · [Microservices Idempotent Consumer](../085-microservices-idempotent-consumer/README.md)
