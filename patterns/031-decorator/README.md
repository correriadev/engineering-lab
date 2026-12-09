# Decorator

## Pattern

A decorator wraps an operation with another operation that has the same call shape. Wrappers add behavior around the underlying call and can be combined in different orders.

## Use case

Use it to add attempt-level metrics, retry, or timing to a partner operation without modifying the operation.

## How it works

```mermaid
flowchart LR
    accTitle: Decorator example
    N1["Request"]
    N2["Retry wrapper"]
    N3["Measure each attempt"]
    N4["Partner operation"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N4 -->|first timeout| N2
```

## In this project

Retry wrapping measurement records two physical attempts when the first attempt times out and the second succeeds.

**Counterexample.** Measurement wrapping retry records a single outer call, which understates traffic when the metric is meant to count attempts.

[DecoratorCountsPhysicalAttempts](PolicyTests.cs) · [Policies.cs](Policies.cs)

## Tradeoffs

- **Benefit.** Cross-cutting behavior stays composable and the underlying operation remains focused on its main responsibility.
- **Cost.** Wrapper order changes timing, retry, and error behavior. Choose and test the composition against the meaning of each metric.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/decorator/) · [Dynamic Proxy](../050-dynamic-proxy/README.md) · [Intercepting Filter](../177-intercepting-filter/README.md)
