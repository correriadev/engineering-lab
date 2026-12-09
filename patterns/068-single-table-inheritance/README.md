# Single Table Inheritance

## Pattern

Single Table Inheritance stores several types in one table, using a discriminator to identify the type of each row. Constraints can enforce which subtype fields belong together.

[Martin Fowler’s enterprise application patterns catalogue](https://martinfowler.com/eaaCatalog/)

## Use case

Use it when payments and returns share most of their stored fields and usually appear together in statement queries.

## How it works

```mermaid
flowchart LR
    accTitle: Single Table Inheritance example
    N1["Movement row"]
    N2["Type discriminator"]
    N3["Require no original link"]
    N4["Require original link"]
    N5["Valid common-table row"]
    N1 --> N2
    N2 -->|payment| N3
    N2 -->|return| N4
    N3 --> N5
    N4 --> N5
```

## In this project

SQLite rejects a row tagged as a payment when the row includes a return's original-payment link.

**Counterexample.** An unchecked version of the table accepts that hybrid row and leaves readers to infer its meaning.

[SingleTableInheritanceRejectsHybridMovements](PersistenceTests.cs) · [Ledger.cs](Ledger.cs)

## Tradeoffs

- **Benefit.** Shared data can be queried from one table without joining subtype tables.
- **Cost.** Subtype-only fields may be nullable, and adding more types increases the number of discriminator and field combinations to enforce.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project. The test creates its own temporary SQLite database.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/single-table-inheritance/) · [Composite Entity](../057-composite-entity/README.md) · [Table Inheritance](../069-table-inheritance/README.md)
