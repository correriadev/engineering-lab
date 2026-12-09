# Adapter

## Pattern

An adapter translates an existing interface into a contract its client expects. The adapter owns the mapping at the boundary so callers can work with their own types.

## Use case

Use it for a payment partner whose status vocabulary differs from the application's settlement states.

## How it works

```mermaid
flowchart LR
    accTitle: Adapter example
    N1["Partner status code"]
    N2["Status adapter"]
    N3{"Known mapping?"}
    N4["Application status"]
    N5["Unknown outcome"]
    N1 --> N2
    N2 --> N3
    N3 -->|yes| N4
    N3 -->|no| N5
```

## In this project

Boundary.Translate maps SET and REJ to settled and rejected. An unrecognized REV2 code becomes unknown.

**Counterexample.** Mapping every unfamiliar code to settled turns a new partner status into an unsupported financial conclusion.

[AdapterMapsOnlyKnownStatuses](ParticipantTests.cs) · [Initiation.cs](Initiation.cs) · [ParticipantContracts.cs](ParticipantContracts.cs)

## Tradeoffs

- **Benefit.** Provider-specific cases are isolated and can be tested with representative input codes.
- **Cost.** A mapping can lose information when the target contract is coarser. Unknown codes need an explicit policy and visibility.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/adapter/) · [Anti-Corruption Layer](../046-anti-corruption-layer/README.md) · [Hexagonal Architecture](../154-hexagonal-architecture/README.md)
