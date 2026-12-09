# Combinator

## Pattern

A combinator takes functions as inputs and returns a combined function. Here a Boolean combinator builds a reusable rule that requires every predicate to pass.

## Use case

Use it to assemble authorization from independently testable checks for activity, destination, amount, and limit.

## How it works

```mermaid
flowchart LR
    accTitle: Combinator example
    N1["Activity and destination"]
    N2["And combinator"]
    N3["Positive amount"]
    N4["Within limit"]
    N5["Eligibility predicate"]
    N1 --> N2
    N3 --> N2
    N4 --> N2
    N2 --> N5
```

## In this project

The exercise tests a matrix of eligibility inputs. The composed predicate rejects an inactive request even when its amount and destination satisfy the other checks.

**Counterexample.** A hand-built variant skips a required active-account check and allows the inactive request.

[CombinatorPreservesAllRequiredPredicates](PolicyTests.cs) · [Policies.cs](Policies.cs)

## Tradeoffs

- **Benefit.** Small predicates stay independently testable while call sites can reuse a complete policy.
- **Cost.** Short-circuit order matters if checks do work or collect diagnostics. Names should make the chosen combination and its required predicates visible.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/combinator/) · [Function Composition](../034-function-composition/README.md) · [Specification](../041-specification/README.md)
