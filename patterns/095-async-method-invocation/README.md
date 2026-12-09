# Async Method Invocation

## Pattern

Async Method Invocation starts an operation and returns a handle that represents its eventual completion. The caller can do other work and still observe the result or failure.

## Use case

Use it for a settlement status query whose response arrives after the caller has resumed processing.

## How it works

```mermaid
flowchart LR
    accTitle: Async Method Invocation example
    N1["Caller"]
    N2["Start lookup"]
    N3["Return pending task"]
    N4["Partner response"]
    N5["Complete task with result or error"]
    N6["Awaiting caller"]
    N1 --> N2
    N2 --> N3
    N4 --> N5
    N5 --> N6
```

## In this project

The task returned by AsyncStatus remains pending until the response is completed with an IOException. Awaiting the task propagates that failure.

**Counterexample.** Discarding the real task and returning a completed one tells the caller that the call finished before its failure arrived.

[Caller_observes_the_operation_that_fails_later](ConcurrencyTests.cs) · [Concurrency.cs](Concurrency.cs)

## Tradeoffs

- **Benefit.** Callers can compose, await, and cancel operations without blocking a thread during asynchronous I/O.
- **Cost.** The caller must retain and observe the operation handle. Cancellation and error handling need to follow the asynchronous call chain.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/async-method-invocation/) · [Callback](../097-callback/README.md) · [Promise](../108-promise/README.md)
