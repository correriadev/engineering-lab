# Version Number

## Pattern

A version number orders successive changes to one record or projection. A receiver compares the incoming version with its current version before applying an update.

## Use case

Use it when payment status projections can receive a delayed earlier update after a newer settlement arrives.

## How it works

```mermaid
flowchart LR
    accTitle: Version Number example
    N1["Incoming update"]
    N2["Compare record versions"]
    N3{"Incoming version newer?"}
    N4["Update state and version"]
    N5["Retain current projection"]
    N1 --> N2
    N2 --> N3
    N3 -->|yes| N4
    N3 -->|no| N5
```

## In this project

The payment record keeps 8,000 cents after receiving an older version through the guarded update.

**Counterexample.** An update without a version check lets the delayed write replace the current value with zero.

[VersionNumberIgnoresOldProjectionUpdate](PersistenceTests.cs) · [Ledger.cs](Ledger.cs)

## Tradeoffs

- **Benefit.** Out-of-order deliveries can be rejected deterministically using record-local version information.
- **Cost.** Producers and consumers need to agree on version ownership, equality, and gaps. A per-record version cannot order unrelated records globally.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project. The test creates its own temporary SQLite database.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/version-number/) · [Optimistic Offline Lock](../064-optimistic-offline-lock/README.md) · [State](../092-state/README.md)
