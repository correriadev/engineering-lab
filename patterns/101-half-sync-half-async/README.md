# Half-Sync/Half-Async

## Pattern

Half-Sync/Half-Async separates asynchronous intake from the layer that processes admitted work. A queue or admission boundary coordinates the different execution models.

[Pattern-Oriented Software Architecture on concurrency](https://www.dre.vanderbilt.edu/~schmidt/POSA/POSA2/conc-patterns.html)

## Use case

Use it when payment requests can arrive while the number of open transactions must remain bounded.

## How it works

```mermaid
flowchart LR
    accTitle: Half-Sync/Half-Async example
    N1["Asynchronous intake"]
    N2["Admission queue"]
    N3{"Execution slot available?"}
    N4["Run job and open transaction"]
    N5["Keep work queued"]
    N1 --> N2
    N2 --> N3
    N3 -->|yes| N4
    N3 -->|no| N5
```

## In this project

One job holds the only execution slot. The test's transaction counter stays at one until that job completes and the queued job starts.

**Counterexample.** Opening transactions as requests arrive makes both transactions active before the execution boundary can limit them.

**Scope.** Tasks and admissions are real in the fixture. A counter represents each transaction opening.

[Only_admitted_work_opens_a_transaction](ConcurrencyTests.cs) · [Concurrency.cs](Concurrency.cs)

## Tradeoffs

- **Benefit.** The intake path can remain responsive while the processing layer protects scarce resources.
- **Cost.** The handoff adds queueing and ownership concerns. Timeouts and overload handling need to cover queued as well as running work.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/half-sync-half-async/) · [Active Object](../093-active-object/README.md) · [Thread-Pool Executor](../110-thread-pool-executor/README.md)
