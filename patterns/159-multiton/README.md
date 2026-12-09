# Multiton

## Pattern

A Multiton retains one instance per key within a registry scope. Requests for the same key reuse the current instance while different keys can resolve separate objects.

## Use case

Use it to reuse a participant-specific client until the client reaches its configured lifetime.

## How it works

```mermaid
flowchart LR
    accTitle: Multiton example
    N1["Participant key"]
    N2["Client registry"]
    N3{"Live entry?"}
    N4["Reuse client"]
    N5["Create and retain new client"]
    N1 --> N2
    N2 --> N3
    N3 -->|yes| N4
    N3 -->|no| N5
```

## In this project

PartnerClients returns the same client for A before its expiry and a new one after expiry. The test also verifies that old keys are evicted.

**Counterexample.** Keeping one distinct client for every historical key grows the registry with participants no longer in use.

[Clients_are_reused_per_participant_and_old_keys_evicted](CompositionTests.cs) · [Composition.cs](Composition.cs)

## Tradeoffs

- **Benefit.** Resources can be reused while configuration remains isolated by participant key.
- **Cost.** Key choice, eviction, synchronization, and disposal determine how safely shared instances can be used.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/multiton/) · [Registry](../146-registry/README.md) · [Singleton](../167-singleton/README.md)
