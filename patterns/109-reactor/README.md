# Reactor

## Pattern

A reactor dispatches ready events to registered handlers. Handlers return control promptly so that pending I/O in one connection does not stop dispatch of other ready work.

## Use case

Use it when a settlement listener must handle ready connections even while another callback is waiting for data.

## How it works

```mermaid
flowchart LR
    accTitle: Reactor example
    N1["Ready events"]
    N2["Reactor dispatcher"]
    N3["Slow handler waiting for I/O"]
    N4["Ready handler proceeds"]
    N1 --> N2
    N2 --> N3
    N2 --> N4
```

## In this project

The controlled dispatcher starts a ready callback while the other callback's task is pending.

**Counterexample.** A serial loop that awaits the blocked callback before dispatching the next leaves ready work idle.

**Scope.** A signal controls pending work in the in-process fixture, making the dispatch order reproducible.

[Dispatching_a_slow_connection_does_not_hold_up_a_ready_connection](ConcurrencyTests.cs) · [Concurrency.cs](Concurrency.cs)

## Tradeoffs

- **Benefit.** One dispatcher can make progress across multiple sources without giving each connection a dedicated waiting thread.
- **Cost.** Long synchronous handlers can still stall dispatch. Error isolation, fairness, and maximum in-flight work need a policy.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/reactor/) · [Async Method Invocation](../095-async-method-invocation/README.md) · [Leader-Followers](../102-leader-followers/README.md)
