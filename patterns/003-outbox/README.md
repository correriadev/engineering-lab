# Transactional Outbox

## Pattern

Transactional Outbox writes a pending message in the transaction that changes business state. A separate relay scans committed outbox records and publishes them after the transaction finishes.

[Chris Richardson’s Transactional Outbox pattern](https://microservices.io/patterns/data/transactional-outbox.html)

## Use case

Use it when confirming a payment must create a settlement notification, even if the producer stops immediately after committing.

## How it works

```mermaid
sequenceDiagram
    participant P as Payment writer
    participant D as SQLite
    participant R as Relay
    P->>D: Begin transaction
    P->>D: Insert payment, hold and outbox row
    P->>D: Commit
    Note over P,D: The writer closes
    R->>D: Open a fresh connection and read the outbox
    D-->>R: Return the committed row for P1
```

## In this project

The SQLite exercise commits payment P1, its hold, and an outbox row. It closes the writer and verifies that a fresh connection can read the outbox row for P1.

**Counterexample.** Inserting P2 directly through the DAO produces a payment with no matching outbox row. The relay has no record from which to recover the message.

**Scope.** The test observes durable storage through a fresh SQLite connection. A publishing relay and broker acknowledgements belong to the deployment design.

[TransactionalOutboxRetainsMessageAfterProducerRestart](SettlementTests.cs) · [Ledger.cs](Ledger.cs)

## Tradeoffs

- **Benefit.** A commit makes the business state and the intent to publish durable together.
- **Cost.** Publication becomes asynchronous. The relay needs retry and retention policies, and a failure after sending can deliver a duplicate that consumers must handle.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project. The test creates its own temporary SQLite database.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/transactional-outbox/) · [Unit of Work](../071-unit-of-work/README.md) · [Microservices Idempotent Consumer](../085-microservices-idempotent-consumer/README.md)
