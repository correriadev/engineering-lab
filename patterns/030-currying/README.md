# Currying

## Pattern

Currying expresses a multi-input function as a series of one-input functions. Applying the configuration argument first yields a function that can be reused for many requests.

## Use case

Use it to bind a daily or overnight limit once and apply the chosen predicate as payments arrive.

## How it works

```mermaid
flowchart LR
    accTitle: Currying example
    N1["Limit in cents"]
    N2["AtMost"]
    N3["Bound request predicate"]
    N4["Payment request"]
    N5["Eligibility result"]
    N1 --> N2
    N2 --> N3
    N4 --> N3
    N3 --> N5
```

## In this project

The daytime predicate accepts the 8,000-cent request and the overnight predicate rejects it. The two predicates keep separate limits.

**Counterexample.** A predicate that reads a mutable shared limit changes behavior when someone later modifies that value.

[CurryingKeepsProfileLimitStable](PolicyTests.cs) · [Policies.cs](Policies.cs)

## Tradeoffs

- **Benefit.** Binding configuration gives the caller a small function with stable captured inputs.
- **Cost.** Closures hide their captured values from the call site. Mutable captures and overlong chains make policy behavior difficult to audit.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/currying/) · [Function Composition](../034-function-composition/README.md) · [Strategy](../042-strategy/README.md)
