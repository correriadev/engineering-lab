# Repository

## Pattern

A repository presents storage through operations that work with domain objects or snapshots. Its contract expresses what the application can load and save without exposing SQL to the caller.

[Martin Fowler’s enterprise application patterns catalogue](https://martinfowler.com/eaaCatalog/)

## Use case

Use it to load a wallet snapshot and apply guarded reservations while sharing one persistence implementation.

## How it works

```mermaid
flowchart LR
    accTitle: Repository example
    N1["Reservation command"]
    N2["WalletRepository"]
    N3["Validate amount"]
    N4["Versioned wallet update"]
    N5["Reject"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N3 -->|negative amount| N5
```

## In this project

WalletRepository rejects a negative 8,000-cent reservation. The test then illustrates the invalid higher balance a direct update can produce.

**Counterexample.** Applying the negative amount through unchecked SQL increases the available balance to 18,000 cents.

[RepositoryEnforcesPositiveReservation](PersistenceTests.cs) · [Ledger.cs](Ledger.cs)

## Tradeoffs

- **Benefit.** Domain callers get a consistent persistence contract and can substitute a test implementation when appropriate.
- **Cost.** Repository operations need enough semantic detail to express invariants and query needs. Direct writers can bypass safeguards unless storage also enforces them.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project. The test creates its own temporary SQLite database.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/repository/) · [Data Access Object (DAO)](../059-data-access-object/README.md) · [Unit of Work](../071-unit-of-work/README.md)
