# Composite Entity

## Pattern

Composite Entity persists an aggregate of related objects through one owner. The aggregate defines which records must change together, even when they live in different tables.

## Use case

Use it when a payment header is only valid with the reservation rows created as part of that payment.

## How it works

```mermaid
flowchart TD
    accTitle: Composite Entity example
    N1["Save payment aggregate"]
    N2["Open transaction"]
    N3["Insert payment header"]
    N4["Insert hold"]
    N5["Commit"]
    N6["Roll back header and hold"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N4 --> N5
    N3 -->|interrupted| N6
```

## In this project

The test interrupts SaveHold after inserting the payment header. The SQLite transaction rolls back both the payment and the hold.

**Counterexample.** Committing the header separately leaves it without a hold. A foreign key rejects an orphan hold but cannot enforce that every separately committed header has a hold.

[CompositeEntityAbortsHeaderAndChildrenTogether](PersistenceTests.cs) · [Ledger.cs](Ledger.cs)

## Tradeoffs

- **Benefit.** One write boundary preserves aggregate invariants for callers that use it consistently.
- **Cost.** Large aggregates increase the work performed in one transaction. Keep the boundary aligned with records that genuinely need atomic updates.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project. The test creates its own temporary SQLite database.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/composite-entity/) · [Table Inheritance](../069-table-inheritance/README.md) · [Unit of Work](../071-unit-of-work/README.md)
