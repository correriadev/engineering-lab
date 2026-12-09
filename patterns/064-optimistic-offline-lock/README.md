# Optimistic Offline Lock

## Pattern

Optimistic Offline Lock checks a version when a change is saved. Work can happen between read and write without holding a lock, and a stale write fails its version guard.

[Martin Fowler’s enterprise application patterns catalogue](https://martinfowler.com/eaaCatalog/)

## Use case

Use it for two reconciliation operators or workers that may read the same wallet before either commits a reservation.

## How it works

```mermaid
flowchart LR
    accTitle: Optimistic Offline Lock example
    N1["Load wallet with version"]
    N2["Prepare reservation"]
    N3{"Update where version matches?"}
    N4["Apply change and advance version"]
    N5["Report stale snapshot"]
    N1 --> N2
    N2 --> N3
    N3 -->|yes| N4
    N3 -->|no| N5
```

## In this project

Two SQLite connections load the same version. The first reserves 8,000 cents and advances the version. The second reservation is rejected as stale.

**Counterexample.** An update that skips the version guard writes a balance computed from an old snapshot over the current value.

[OptimisticOfflineLockRejectsStaleWriter](PersistenceTests.cs) · [Ledger.cs](Ledger.cs)

## Tradeoffs

- **Benefit.** Operations can proceed without holding a long-lived lock while users or workers prepare changes.
- **Cost.** Conflicts must be surfaced or retried with fresh data. Every writer needs to participate in the version protocol.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project. The test creates its own temporary SQLite database.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/optimistic-offline-lock/) · [Repository](../065-repository/README.md) · [Version Number](../072-version-number/README.md)
