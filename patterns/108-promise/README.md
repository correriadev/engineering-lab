# Promise

## Pattern

A promise represents one future completion. It resolves with a value, rejects with an error, or completes as canceled according to the underlying operation.

## Use case

Use it to expose a callback-based settlement lookup through an awaitable C# task.

## How it works

```mermaid
flowchart LR
    accTitle: Promise example
    N1["Callback API"]
    N2["Task completion source"]
    N3["Settled result"]
    N4["Faulted task"]
    N5["Canceled task"]
    N1 --> N2
    N2 -->|success| N3
    N2 -->|failure| N4
    N2 -->|cancellation| N5
```

## In this project

The adapter preserves timeout, cancellation, and success as three distinct task outcomes.

**Counterexample.** Returning a settled string from a timeout handler treats a failed lookup as a successful payment confirmation.

[Timeout_and_cancellation_are_not_payment_success](ConcurrencyTests.cs) · [Concurrency.cs](Concurrency.cs)

## Tradeoffs

- **Benefit.** Callers can compose and await the result without managing the original callback interface.
- **Cost.** The bridge must handle repeated callbacks, cancellation registration, and failures that occur before a callback is scheduled.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/promise/) · [Async Method Invocation](../095-async-method-invocation/README.md) · [Callback](../097-callback/README.md)
