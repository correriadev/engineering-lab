# Separated Interface

## Pattern

Separated Interface places a contract apart from its implementations. The client depends on the contract and receives a concrete implementation through wiring.

## Use case

Use it to let a reconciliation facade work with a wire adapter in production and an in-memory adapter during tests.

## How it works

```mermaid
flowchart LR
    accTitle: Separated Interface example
    N1["QueryFacade"]
    N2["IStatusPort"]
    N3["WireStatusPort"]
    N4["StatusStub"]
    N1 --> N2
    N3 --> N2
    N4 --> N2
```

## In this project

The same facade obtains a settled outcome through both IStatusPort implementations.

**Counterexample.** A consumer signature that requires StatusStub cannot be called with a WireStatusPort.

[SeparatedInterfaceAllowsAlternateImplementations](ParticipantTests.cs) · [ParticipantContracts.cs](ParticipantContracts.cs)

## Tradeoffs

- **Benefit.** The client stays independent of transport details, and adapters can share contract tests.
- **Cost.** An interface needs a stable purpose. A contract designed around the first implementation can leak its assumptions into every other adapter.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/separated-interface/) · [Adapter](../045-adapter/README.md) · [Hexagonal Architecture](../154-hexagonal-architecture/README.md)
