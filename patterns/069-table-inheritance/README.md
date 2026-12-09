# Table Inheritance

## Pattern

Table Inheritance maps a type hierarchy across related tables. Common fields live in the base table, and subtype fields live in a table linked by identity.

[Martin Fowler’s enterprise application patterns catalogue](https://martinfowler.com/eaaCatalog/)

## Use case

Use it for a movement with shared amount fields and a return subtype with an original-payment link.

## How it works

```mermaid
flowchart LR
    accTitle: Table Inheritance example
    N1["Base movement table"]
    N2["Shared movement ID"]
    N3["Return subtype table"]
    N4["Join"]
    N5["Complete return"]
    N1 --> N2
    N3 --> N2
    N2 --> N4
    N4 --> N5
```

## In this project

Joining the movement with its return row reads a 2,000-cent return. A foreign key rejects a subtype row without its base movement.

**Counterexample.** A loose subtype table admits an orphan row with no base amount or identity record.

[TableInheritanceRequiresTheBaseRecord](PersistenceTests.cs) · [Ledger.cs](Ledger.cs)

## Tradeoffs

- **Benefit.** Subtype columns and constraints stay specific to the type that owns them.
- **Cost.** Materializing a subtype requires joins, and writes spanning base and subtype records need a consistent transaction.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project. The test creates its own temporary SQLite database.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/table-inheritance/) · [Composite Entity](../057-composite-entity/README.md) · [Single Table Inheritance](../068-single-table-inheritance/README.md)
