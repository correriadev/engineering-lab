# Hexagonal Architecture

## Pattern

Hexagonal Architecture organizes application interactions around ports. Adapters translate between the application's contracts and technologies such as HTTP, storage, or an in-memory test double.

[Alistair Cockburn’s Ports and Adapters article](https://alistair.cockburn.us/hexagonal-architecture)

## Use case

Use it when a settlement lookup should behave the same with a real transport adapter and a test adapter.

## How it works

```mermaid
flowchart LR
    accTitle: Hexagonal Architecture example
    N1["Payment workflow"]
    N2["Status port"]
    N3["In-memory adapter"]
    N4["HTTP adapter"]
    N5["Partner response"]
    N1 --> N2
    N2 --> N3
    N2 --> N4
    N4 --> N5
```

## In this project

Both implementations of IPartnerStatus return settled for the fixture. The HTTP adapter handles a payload containing an extra field.

**Counterexample.** Comparing the complete JSON string ties a caller to an exact wire shape and fails on an additive field.

**Scope.** The HTTP adapter uses HttpClient with a controlled HttpMessageHandler. Both adapters exercise the same application port.

[Both_lookup_adapters_pass_the_same_status_contract](CompositionTests.cs) · [Composition.cs](Composition.cs)

## Tradeoffs

- **Benefit.** Core callers can share one contract while transport and storage details vary at the edges.
- **Cost.** Ports and adapters add types and translation code. Contracts need shared behavioral tests to keep substitutes honest.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/hexagonal-architecture/) · [Adapter](../045-adapter/README.md) · [Clean Architecture](../150-clean-architecture/README.md)
