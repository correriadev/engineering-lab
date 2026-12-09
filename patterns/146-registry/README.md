# Registry

## Pattern

A registry gives callers a known lookup point for named services, adapters, or shared values. Its registration contract defines collisions and unknown names.

[Martin Fowler’s enterprise application patterns catalogue](https://martinfowler.com/eaaCatalog/)

## Use case

Use it to select the adapter for a named payment participant with a clear failure for conflicting setup.

## How it works

```mermaid
flowchart TD
    accTitle: Registry example
    N1["Adapter registration"]
    N2["Registry"]
    N3{"Key already registered?"}
    N4["Report collision"]
    N5["Store adapter"]
    N6["Client key"]
    N7["Resolve adapter or report missing key"]
    N1 --> N2
    N2 --> N3
    N3 -->|yes| N4
    N3 -->|no| N5
    N6 --> N2
    N2 --> N7
```

## In this project

Adapters rejects a second registration for the same name and reports an unknown lookup key. The original adapter remains available.

**Counterexample.** Unconditional assignment in a dictionary silently replaces an adapter registered earlier.

[Adapter_collision_and_missing_key_are_observable](TopologyTests.cs) · [Topology.cs](Topology.cs)

## Tradeoffs

- **Benefit.** Keyed lookup centralizes registration and makes supported names inspectable.
- **Cost.** A global registry hides dependencies and can leak state between tests. Prefer explicit scope and startup checks when lookup is required.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/registry/) · [Factory Kit](../013-factory-kit/README.md) · [Service Locator](../166-service-locator/README.md)
