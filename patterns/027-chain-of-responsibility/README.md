# Chain of Responsibility

## Pattern

Chain of Responsibility passes a request through linked handlers. A handler can stop the chain with a result or forward the request to the next handler.

## Use case

Use it for ordered authorization checks when an invalid amount, insufficient funds, or a policy limit should each produce a specific rejection.

## How it works

```mermaid
flowchart LR
    accTitle: Chain of Responsibility example
    N1["Request"]
    N2{"Positive amount?"}
    N3{"Funds available?"}
    N4{"Within policy limit?"}
    N5["No rejection"]
    N6["Limit error"]
    N1 --> N2
    N2 -->|yes| N3
    N3 -->|yes| N4
    N4 -->|yes| N5
    N4 -->|no| N6
```

## In this project

The amount and funds checks forward an 8,001-cent request. The final 8,000-cent limit check reports the limit error.

**Counterexample.** Leaving the limit handler out of the chain returns no error for the same amount.

[ChainOfResponsibilityMustVisitTheLimitCheck](PolicyTests.cs) · [Policies.cs](Policies.cs)

## Tradeoffs

- **Benefit.** Handlers can be combined and reordered as policies change, and the failure can identify the check that stopped processing.
- **Cost.** Order and completeness become part of correctness. A misconfigured chain can silently skip a check.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/chain-of-responsibility/) · [Specification](../041-specification/README.md) · [Intercepting Filter](../177-intercepting-filter/README.md)
