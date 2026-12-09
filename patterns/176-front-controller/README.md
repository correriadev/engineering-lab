# Front Controller

## Pattern

Front Controller centralizes request intake and dispatch before handing a request to a more specific handler. It can provide consistent routing and common edge behavior.

[Martin Fowler’s enterprise application patterns catalogue](https://martinfowler.com/eaaCatalog/)

## Use case

Use it to dispatch portal requests and handle unknown paths with one defined result.

## How it works

```mermaid
flowchart LR
    accTitle: Front Controller example
    N1["Incoming request"]
    N2["Front controller"]
    N3{"Registered route?"}
    N4["Invoke handler"]
    N5["Return 404"]
    N1 --> N2
    N2 --> N3
    N3 -->|yes| N4
    N3 -->|no| N5
```

## In this project

The dispatcher returns a 404 for an unknown path and sends requests for `/instant-payments` to its handler exactly once.

**Counterexample.** A catch-all route returning success hides an unsupported path from callers.

**Scope.** The fixture dispatches a route string in memory. A real web server integrates routing with HTTP middleware.

[Unmapped_routes_are_explicit_and_domain_rules_are_delegated](PortalTests.cs) · [Portal.cs](Portal.cs)

## Tradeoffs

- **Benefit.** One entry point provides a consistent policy for routing and shared request processing.
- **Cost.** A front controller can become hard to maintain if it also owns page workflows and domain rules. Keep the dispatch boundary clear.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/front-controller/) · [Intercepting Filter](../177-intercepting-filter/README.md) · [Page Controller](../185-page-controller/README.md)
