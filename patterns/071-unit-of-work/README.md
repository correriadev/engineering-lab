# Unit of Work

## Pattern

A Unit of Work coordinates the writes belonging to a business operation and commits or rolls them back together. The same boundary also defines what independent readers can see.

[Martin Fowler’s enterprise application patterns catalogue](https://martinfowler.com/eaaCatalog/)

## Use case

Use it when a payment, its reservation, and the message to publish must land as one operation.

## How it works

```mermaid
flowchart TD
    accTitle: Unit of Work example
    N1["Begin unit of work"]
    N2["Insert payment"]
    N3["Add hold"]
    N4["Add outbox row"]
    N5["Commit"]
    N6["Roll back entire unit"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N4 --> N5
    N3 -->|failure before outbox| N6
```

## In this project

A failure before the outbox write rolls back the hold. A successful rerun makes the hold and corresponding outbox row visible through an independent SQLite connection.

**Counterexample.** Writing payment and hold records separately leaves a committed hold with no corresponding outbox entry.

[UnitOfWorkIncludesDurableOutbox](PersistenceTests.cs) · [Ledger.cs](Ledger.cs)

## Tradeoffs

- **Benefit.** The write boundary makes related effects consistent and gives failure handling one place to operate.
- **Cost.** Larger units use more transaction resources and can increase contention. Effects outside the database need their own coordination.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project. The test creates its own temporary SQLite database.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/unit-of-work/) · [Transactional Outbox](../003-outbox/README.md) · [Composite Entity](../057-composite-entity/README.md)
