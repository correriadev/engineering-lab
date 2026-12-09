# Data Access Object (DAO)

## Pattern

A Data Access Object encapsulates storage operations behind methods named for the data being retrieved or changed. It isolates SQL and row mapping from the caller.

## Use case

Use it to query a limited list of payments by participant while keeping authorization in the domain workflow.

## How it works

```mermaid
flowchart TD
    accTitle: Data Access Object (DAO) example
    N1["Party key and limit"]
    N2["PaymentDao"]
    N3["Validate limit"]
    N4["Parameterized query"]
    N5["Matching rows"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N4 --> N5
```

## In this project

PaymentDao returns the matching payment for party B within the requested limit and rejects a negative limit. The read creates no debit.

**Counterexample.** A matching row does not establish that the caller can authorize settlement or debit funds.

[DaoLimitsReadScopeWithoutAuthorizingMoney](PersistenceTests.cs) · [Ledger.cs](Ledger.cs)

## Tradeoffs

- **Benefit.** SQL, parameters, and result mapping have one owner, and callers can test business decisions independently.
- **Cost.** A DAO can grow into a broad query surface as callers add special cases. Business rules can become scattered if callers treat successful queries as authorization.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project. The test creates its own temporary SQLite database.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/data-access-object/) · [Data Mapper](../060-data-mapper/README.md) · [Repository](../065-repository/README.md)
