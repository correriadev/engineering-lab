# Service Locator

## Pattern

A service locator resolves a dependency at runtime by a key or interface. Callers pull a collaborator from a registry when they need it.

## Use case

Use it for a boundary where plugins are registered dynamically and resolution occurs only after loading the available implementations.

## How it works

```mermaid
flowchart LR
    accTitle: Service Locator example
    N1["Request collaborator by interface"]
    N2["Locator"]
    N3{"Registration exists?"}
    N4["Return configured service"]
    N5["Report missing registration"]
    N1 --> N2
    N2 --> N3
    N3 -->|yes| N4
    N3 -->|no| N5
```

## In this project

Resolving IBalances before registration throws. After registration it returns the same account store used by the reservation service.

**Counterexample.** Assuming a configuration is complete without exercising resolution can postpone a missing registration until a user invokes the affected operation.

[Missing_runtime_registration_surfaces_during_resolution](CompositionTests.cs) · [Composition.cs](Composition.cs)

## Tradeoffs

- **Benefit.** Dynamic resolution can support late selection when the available implementations depend on the environment.
- **Cost.** Dependencies are harder to see at the call site and missing registrations move failures to runtime. The locator needs a clear scope and initialization policy.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/service-locator/) · [Registry](../146-registry/README.md) · [Dependency Injection](../152-dependency-injection/README.md)
