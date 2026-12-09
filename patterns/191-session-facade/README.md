# Session Facade

## Pattern

A Session Facade presents a coarse-grained operation over several business objects or services. It can return a detached result so callers do not retain the resources used to assemble it.

## Use case

Use it for operator support that needs payment status and notice information through one lookup.

## How it works

```mermaid
flowchart LR
    accTitle: Session Facade example
    N1["Operator support call"]
    N2["SupportFacade"]
    N3["Payment status read"]
    N4["Notice read"]
    N5["Detached support bundle"]
    N1 --> N2
    N2 --> N3
    N2 --> N4
    N3 --> N5
    N4 --> N5
```

## In this project

SupportFacade makes two reads and returns a bundle containing settled status and a missing notice.

**Counterexample.** Keeping a shared transaction locked while the operator reviews the result prevents another operation from acquiring it in the fixture.

[Support_read_returns_a_detached_bundle_to_the_operator](PortalTests.cs) · [Portal.cs](Portal.cs)

## Tradeoffs

- **Benefit.** The caller gets one operation with a consistent result shape and no ownership of internal resources.
- **Cost.** Large facades can accumulate unrelated operations. The result's freshness and failure semantics still need to be specified.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/session-facade/) · [Facade](../002-facade/README.md) · [Service Layer](../165-service-layer/README.md)
