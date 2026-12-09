# Thread-Pool Executor

## Pattern

A thread-pool executor submits jobs to a managed execution pool with bounded active work. This exercise models the admission limit with a semaphore around tasks.

## Use case

Use it to cap how many reports can actively use a shared resource while other reports wait to start.

## How it works

```mermaid
flowchart LR
    accTitle: Thread-Pool Executor example
    N1["Eight export jobs"]
    N2["Executor admission"]
    N3{"Slot available?"}
    N4["Run one of two active jobs"]
    N5["Wait for a slot"]
    N1 --> N2
    N2 --> N3
    N3 -->|yes| N4
    N3 -->|no| N5
```

## In this project

With two slots, only two of eight blocked jobs enter the active section before release. The unchecked variant starts all eight.

**Counterexample.** Starting every job immediately consumes capacity at the dependency before the application can apply a concurrency limit.

**Scope.** The semaphore governs entry into the job body. The assertion is about admission, independent of OS thread scheduling.

[Queued_exports_do_not_acquire_every_slot](ConcurrencyTests.cs) · [Concurrency.cs](Concurrency.cs)

## Tradeoffs

- **Benefit.** A cap makes active work more predictable and protects the resource during bursts.
- **Cost.** Queued work adds wait time and still consumes memory. Choose a bound and an overload policy that fit the dependency.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/thread-pool-executor/) · [Half-Sync/Half-Async](../101-half-sync-half-async/README.md) · [Bulkhead](../116-microservices-bulkhead/README.md)
