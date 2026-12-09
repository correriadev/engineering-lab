# DAO Factory

## Pattern

A DAO Factory creates data-access objects for a chosen storage profile. Related writers created from the same connection or factory use a consistent database and configuration.

## Use case

Use it when payment, hold, and outbox writers must agree on the physical database even if several test or deployment profiles exist.

## How it works

```mermaid
flowchart LR
    accTitle: DAO Factory example
    N1["Selected database profile"]
    N2["DaoFactory"]
    N3["Compatible ledger session"]
    N4["Payment and hold writes"]
    N5["Outbox write"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N3 --> N5
```

## In this project

The compatible factory writes an outbox row in the intended SQLite database. A second database contains a payment that the first database cannot reference as a hold.

**Counterexample.** Mixing DAOs from different profiles leaves the expected parent payment absent from the database receiving the dependent write.

[DaoFactoryKeepsWritersInTheSameProfile](PersistenceTests.cs) · [Ledger.cs](Ledger.cs)

## Tradeoffs

- **Benefit.** The connection profile is selected once and applied consistently to related data operations.
- **Cost.** Factory wiring needs clear connection and transaction lifetimes. One factory alone cannot make operations across separate databases atomic.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project. The test creates its own temporary SQLite database.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/dao-factory/) · [Data Access Object (DAO)](../059-data-access-object/README.md) · [Unit of Work](../071-unit-of-work/README.md)
