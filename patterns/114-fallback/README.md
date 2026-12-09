# Fallback

## Pattern

A fallback produces a documented degraded result when the primary path fails. It preserves enough provenance for the caller to judge what the result can support.

## Use case

Use it for a receipt status page that may display a cached observation while a settlement partner is unavailable.

## How it works

```mermaid
flowchart TD
    accTitle: Fallback example
    N1["Status lookup"]
    N2{"Partner query succeeds?"}
    N3["Return current observation"]
    N4["Return cached status with age and source"]
    N1 --> N2
    N2 -->|yes| N3
    N2 -->|no| N4
```

## In this project

The fallback reports pending from the cache and keeps the observation's original age.

**Counterexample.** Returning an invented settled result would give a stronger conclusion than the available evidence supports.

[Fallback_exposes_age_and_source_instead_of_assuming_success](CapacityTests.cs) · [Capacity.cs](Capacity.cs)

## Tradeoffs

- **Benefit.** Read-oriented features can remain useful during partial outages.
- **Cost.** Stale data needs explicit labeling and time limits. A fallback suitable for display may be unsafe for authorization or money movement.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/fallback/) · [Circuit Breaker](../113-circuit-breaker/README.md) · [Caching](../138-caching/README.md)
