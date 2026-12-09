# Identity Map

## Pattern

An Identity Map retains objects by identity within a session. Repeated loads for the same key return the same object in that session.

[Martin Fowler’s enterprise application patterns catalogue](https://martinfowler.com/eaaCatalog/)

## Use case

Use it when multiple operations in one reconciliation session share references to the same payment record.

## How it works

```mermaid
flowchart LR
    accTitle: Identity Map example
    N1["Load P1"]
    N2["Session identity map"]
    N3{"Cached?"}
    N4["Return same object"]
    N5["Read row and retain object"]
    N1 --> N2
    N2 --> N3
    N3 -->|yes| N4
    N3 -->|no| N5
```

## In this project

Two reads of P1 from the first map return the same instance. A fresh map sees version 2 after an update while the first map still holds version 1.

**Counterexample.** Keeping the initial map beyond its session would continue to serve the older version after the underlying row changed.

[IdentityMapIsScopedToOneSession](PersistenceTests.cs) · [Ledger.cs](Ledger.cs)

## Tradeoffs

- **Benefit.** A session avoids repeated loads and inconsistent instances of the same entity.
- **Cost.** The map deliberately retains a snapshot. Its scope, invalidation, and size must match the session lifecycle.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project. The test creates its own temporary SQLite database.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/identity-map/) · [Optimistic Offline Lock](../064-optimistic-offline-lock/README.md) · [Version Number](../072-version-number/README.md)
