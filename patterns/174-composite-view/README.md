# Composite View

## Pattern

Composite View builds one screen from separately owned view sections. Each section can have its own data source and error or empty state.

[Martin Fowler’s enterprise application patterns catalogue](https://martinfowler.com/eaaCatalog/)

## Use case

Use it for a receipt page where a status section should remain visible while an optional timeline is unavailable.

## How it works

```mermaid
flowchart LR
    accTitle: Composite View example
    N1["Receipt section"]
    N2["Compose receipt page"]
    N3["Timeline section"]
    N4["Empty timeline section"]
    N5["Display receipt and timeline states"]
    N1 --> N2
    N3 -->|unavailable| N4
    N4 --> N2
    N2 --> N5
```

## In this project

The composed card contains a settled receipt section and an empty timeline section after the timeline loader throws.

**Counterexample.** Building one string by directly calling both loaders aborts the entire card when the timeline loader fails.

[Receipt_survives_timeline_failure_as_a_distinct_section](PortalTests.cs) · [Portal.cs](Portal.cs)

## Tradeoffs

- **Benefit.** Sections can be reused and can represent partial failure without suppressing successful content.
- **Cost.** The compositor must define which sections are optional and coordinate layout and shared context. Independent calls can also produce snapshots from different times.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/composite-view/) · [Microservices Client-Side UI Composition](../179-microservices-client-side-ui-composition/README.md) · [Template View](../192-templateview/README.md)
