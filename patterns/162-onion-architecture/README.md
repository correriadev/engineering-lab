# Onion Architecture

## Pattern

Onion Architecture places the domain at the center and directs dependencies toward it. Application operations use inner contracts, and infrastructure implements them from an outer layer.

[Jeffrey Palermo’s Onion Architecture article](https://jeffreypalermo.com/2008/07/the-onion-architecture-part-1/)

## Use case

Use it to run a reservation with an in-memory account adapter and keep database-specific types outside the core.

## How it works

```mermaid
flowchart LR
    accTitle: Onion Architecture example
    N1["Infrastructure adapter"]
    N2["Core account port"]
    N3["Application use case"]
    N4["Balance domain object"]
    N1 --> N2
    N3 --> N2
    N2 --> N4
```

## In this project

ReserveFunds runs through IBalances and leaves 2,000 cents. Reflection confirms that the port exposes a domain Balance.

**Counterexample.** Making the core accept an infrastructure-shaped parameter couples its contract to an outer implementation.

[Reservation_runs_with_an_in_memory_adapter_and_domain_types](CompositionTests.cs) · [Composition.cs](Composition.cs)

## Tradeoffs

- **Benefit.** The domain and its use cases can be exercised with adapters chosen for the environment.
- **Cost.** Defining the right inner contracts takes design effort. Thin layers offer limited value when they simply repeat one another.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/onion-architecture/) · [Clean Architecture](../150-clean-architecture/README.md) · [Hexagonal Architecture](../154-hexagonal-architecture/README.md)
