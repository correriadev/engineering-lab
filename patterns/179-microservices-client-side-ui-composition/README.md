# Microservices Client-Side UI Composition

## Pattern

Client-Side UI Composition lets a client assemble independent UI modules. Each module owns its rendering and can expose a local fallback if a neighboring module is unavailable.

## Use case

Use it for a portal with separate support and statement modules that should load independently.

## How it works

```mermaid
flowchart LR
    accTitle: Microservices Client-Side UI Composition example
    N1["Portal host"]
    N2["Support module"]
    N3["Local unavailable state"]
    N4["Statement module"]
    N5["Render p1"]
    N6["Composed screen"]
    N1 --> N2
    N2 --> N3
    N1 --> N4
    N4 --> N5
    N3 --> N6
    N5 --> N6
```

## In this project

The C# composition fixture renders the statement value p1 even when the support loader throws.

**Counterexample.** Running both loaders in one unguarded render step prevents the statement from appearing after the support failure.

**Scope.** The C# fixture exercises section composition in memory, independent of the shared study site.

[Independent_portal_modules_mount_when_neighbour_is_unavailable](PortalTests.cs) · [Portal.cs](Portal.cs)

## Tradeoffs

- **Benefit.** Modules can evolve independently and isolate some presentation failures at the composition boundary.
- **Cost.** Shared design, dependency loading, authentication, and accessibility contracts still require coordination. The fixture models behavior without a browser.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/microservices-client-side-ui-composition/) · [Composite View](../174-composite-view/README.md) · [Microservices Aggregator](../178-microservices-aggregrator/README.md)
