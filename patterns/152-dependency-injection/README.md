# Dependency Injection

## Pattern

Dependency Injection supplies required collaborators from outside a component. Constructor injection makes the dependencies visible when the component is created.

## Use case

Use it to run a reservation against a seeded account store and replay it at a known time.

## How it works

```mermaid
flowchart LR
    accTitle: Dependency Injection example
    N1["Seeded account store"]
    N2["ReserveFunds"]
    N3["Controlled clock"]
    N4["Reservation result and observed time"]
    N1 --> N2
    N3 --> N2
    N2 --> N4
```

## In this project

ReserveFunds receives a test account source and a clock returning tick 7. It reports 2,000 cents remaining at that tick.

**Counterexample.** Constructing an empty store and using the wall clock makes the exercise fail for a missing account and prevents deterministic replay.

[Clock_and_balance_source_are_configurable_for_replay](CompositionTests.cs) · [Composition.cs](Composition.cs)

## Tradeoffs

- **Benefit.** Dependencies can be replaced in tests and configured for different environments.
- **Cost.** Composition still needs a clear owner and lifecycle. Too many dependencies can indicate that a component has several separate responsibilities.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/dependency-injection/) · [Hexagonal Architecture](../154-hexagonal-architecture/README.md) · [Service Locator](../166-service-locator/README.md)
