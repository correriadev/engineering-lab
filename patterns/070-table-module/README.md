# Table Module

## Pattern

A Table Module groups business rules for a set of rows in one component. Its operations work on tabular data such as a query result, table, or view.

[Martin Fowler’s enterprise application patterns catalogue](https://martinfowler.com/eaaCatalog/)

## Use case

Use it for a reconciliation operation that marks eligible feed rows belonging to one participant.

## How it works

```mermaid
flowchart LR
    accTitle: Table Module example
    N1["Participant selector"]
    N2["Reconciliation operation"]
    N3["Scoped table update"]
    N4["Matched rows"]
    N5["Participant total"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N4 --> N5
```

## In this project

Filtering the update by participant marks rows totaling 5 cents. The example's unscoped update marks rows totaling 10 cents.

**Counterexample.** A table-wide update that omits the participant condition changes records outside the operation's intended scope.

[TableModuleReconcilesOnlyTheSelectedParticipant](PersistenceTests.cs) · [Ledger.cs](Ledger.cs)

## Tradeoffs

- **Benefit.** Set-based rules can process many rows in one operation and fit relational workflows with natural table boundaries.
- **Cost.** Scope and invariants depend on the affected row set. Rules spread across several modules can be difficult to coordinate without a transaction.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project. The test creates its own temporary SQLite database.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/table-module/) · [Transaction Script](../044-transaction-script/README.md) · [Data Access Object (DAO)](../059-data-access-object/README.md)
