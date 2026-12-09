# Strategy

## Pattern

Strategy makes an algorithm replaceable behind a shared operation. The caller selects a strategy, and the context delegates the decision without embedding each algorithm.

## Use case

Use it to choose different authorization policies for ordinary days and holidays.

## How it works

```mermaid
flowchart LR
    accTitle: Strategy example
    N1["Payment and selected policy"]
    N2["LimitService"]
    N3["Business-day strategy"]
    N4["Reservation decision"]
    N5["Holiday strategy"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N2 --> N5
    N5 --> N4
```

## In this project

A business-day strategy allows the 8,000-cent payment while a holiday strategy declines it under a 2,000-cent ceiling.

**Counterexample.** Separate mobile and portal policy branches give opposite decisions for the same holiday request.

[StrategyReplacesWholeAuthorizationPolicy](PolicyTests.cs) · [Policies.cs](Policies.cs)

## Tradeoffs

- **Benefit.** The context stays stable while algorithms can be tested, configured, and replaced independently.
- **Cost.** Strategy selection is itself a decision that needs an owner. Each algorithm must satisfy the same input and result contract.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/strategy/) · [Rule Engine](../039-rule-engine/README.md) · [Retry](../120-retry/README.md)
