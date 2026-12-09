# Factory Kit

## Pattern

A factory kit assembles a set of named creation functions as a configuration unit. It can check that all required factories are present before the application accepts work.

## Use case

Use it when payment channels vary by deployment and both account and key routes must be available before funds can be reserved.

## How it works

```mermaid
flowchart LR
    accTitle: Factory Kit example
    N1["Route definitions"]
    N2["RouteKit"]
    N3{"All required modes present?"}
    N4["Resolve route and start work"]
    N5["Reject configuration"]
    N1 --> N2
    N2 --> N3
    N3 -->|yes| N4
    N3 -->|no| N5
```

## In this project

RouteKit rejects a configuration containing only the key factory when both modes are required.

**Counterexample.** With an unchecked map, the example first reserves R$80.00 from R$100.00 and then hits a missing account factory, leaving R$20.00 available.

[FactoryKitDetectsMissingRouteBeforeReserving](InitiationTests.cs) · [Initiation.cs](Initiation.cs)

## Tradeoffs

- **Benefit.** A complete kit can fail during setup and keep incomplete configuration away from side-effecting workflows.
- **Cost.** Startup validation checks what the kit declares. Factory behavior and dependencies still require tests.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/factory-kit/) · [Abstract Factory](../006-abstract-factory/README.md) · [Registry](../146-registry/README.md)
