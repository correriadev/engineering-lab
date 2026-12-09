# Rate Limiting

## Pattern

Rate Limiting meters requests against a limit over a time window. A key such as client identity defines which requests share a counter.

## Use case

Use it to keep one client's repeated status queries from consuming another client's request budget.

## How it works

```mermaid
flowchart LR
    accTitle: Rate Limiting example
    N1["Request with client ID"]
    N2["Load client window"]
    N3{"Budget available?"}
    N4["Record admission and proceed"]
    N5["Refuse until the window renews"]
    N1 --> N2
    N2 --> N3
    N3 -->|yes| N4
    N3 -->|no| N5
```

## In this project

The one-request window denies A's second call, still accepts B's call, and permits A when the window expires. A concurrent check admits exactly one request under the same key.

**Counterexample.** One global key lets A consume the slot B would otherwise have.

[Clients_have_independent_windows](CapacityTests.cs) · [Capacity.cs](Capacity.cs)

## Tradeoffs

- **Benefit.** Independent counters enforce a predictable budget per client.
- **Cost.** Window boundaries can admit short bursts, and exact enforcement across replicas requires shared or coordinated state.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/rate-limiting-pattern/) · [Load Shedding](../117-microservices-load-shedding/README.md) · [Throttling](../121-throttling/README.md)
