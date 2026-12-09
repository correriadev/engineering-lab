# Microservices Messaging

## Pattern

Microservices Messaging uses messages across service boundaries. A versioned envelope identifies the event separately from any particular transport or delivery attempt.

## Use case

Use it when settlement producers change their wire schema while consumers must continue to associate older and newer deliveries with the same event.

## How it works

```mermaid
flowchart LR
    accTitle: Microservices Messaging example
    N1["v1 envelope with id"]
    N2["Envelope reader"]
    N3["v2 envelope with eventId"]
    N4["Canonical event E1"]
    N5["Consumer"]
    N1 --> N2
    N3 --> N2
    N2 --> N4
    N4 --> N5
```

## In this project

The test reads version 1 with the historical id field and version 2 with eventId. Both normalize to the same change E1, even with different delivery timestamps.

**Counterexample.** Using transport metadata such as arrival time as identity would give the two deliveries different deduplication keys.

[MicroservicesMessagingPreservesIdentityAcrossVersions](SettlementTests.cs) · [Settlement.cs](Settlement.cs)

## Tradeoffs

- **Benefit.** Services can evolve the message representation independently when envelope compatibility and identity stay explicit.
- **Cost.** Message evolution needs version support and compatibility tests. Transport acknowledgements, duplicates, and delivery order have separate contracts.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/microservices-messaging/) · [Tolerant Reader](../055-tolerant-reader/README.md) · [Microservices Idempotent Consumer](../085-microservices-idempotent-consumer/README.md)
