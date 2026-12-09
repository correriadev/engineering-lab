# Specification

## Pattern

A specification captures a named business criterion as a reusable predicate. Specifications can be combined and shared by operations that must make the same eligibility decision.

## Use case

Use it for one reservation eligibility rule wherever a payment request is accepted or processed.

## How it works

```mermaid
flowchart LR
    accTitle: Specification example
    N1["Request"]
    N2["Eligibility specification"]
    N3["Active and valid destination"]
    N4["Positive amount within limit"]
    N5["Eligibility result"]
    N1 --> N2
    N2 --> N3
    N2 --> N4
    N3 --> N5
    N4 --> N5
```

## In this project

The exercise checks the same rule at 7,999, 8,000, and 8,001 cents. The first two amounts pass, and the final one fails.

**Counterexample.** Duplicating the rule in separate components can change which boundary values are allowed when one copy is updated.

[SpecificationKeepsApiAndWorkerAligned](PolicyTests.cs) · [Policies.cs](Policies.cs)

## Tradeoffs

- **Benefit.** The criterion has one implementation and can be tested around thresholds without running a service.
- **Cost.** Reuse works only when the callers share the same definition and data. Translating a predicate into storage queries can require additional checks.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/specification/) · [Combinator](../029-combinator/README.md) · [Strategy](../042-strategy/README.md)
