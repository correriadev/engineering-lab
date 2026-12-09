# Monad

## Pattern

A result monad wraps a success value or a failure and defines how to compose functions that produce the same kind of result. Bind invokes the next operation only for a successful value.

## Use case

Use it to resolve a recipient, validate the request, and debit funds only if the previous steps succeeded.

## How it works

```mermaid
flowchart LR
    accTitle: Monad example
    N1["Destination result"]
    N2{"Lookup succeeded?"}
    N3["Bind debit operation"]
    N4["Return original failure"]
    N1 --> N2
    N2 -->|yes| N3
    N2 -->|no| N4
```

## In this project

Binding a debit function to a failed destination lookup preserves the original error. The debit function is called zero times.

**Counterexample.** A legacy fallback substitutes a default account for a missing key, making the failed lookup appear usable.

[MonadPreservesFirstFailureAndSkipsTheDebit](PolicyTests.cs) · [Policies.cs](Policies.cs)

## Tradeoffs

- **Benefit.** One composition rule preserves failures consistently through a pipeline and protects later effects from invalid inputs.
- **Cost.** Every participating operation needs a compatible result contract. A separate design decision is required when the caller needs all errors in one response.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/monad/) · [Function Composition](../034-function-composition/README.md) · [Promise](../108-promise/README.md)
