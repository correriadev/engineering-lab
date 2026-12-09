# Master-Worker

## Pattern

Master-Worker places work assignment with a coordinator and processing with workers. The coordinator tracks outstanding work until completion is acknowledged or the assignment expires.

## Use case

Use it to distribute reconciliation partitions while recovering a partition from a worker that disappears before acknowledging it.

## How it works

```mermaid
flowchart LR
    accTitle: Master-Worker example
    N1["Pending partition"]
    N2["Assign to worker"]
    N3{"Acknowledged?"}
    N4["Mark complete"]
    N5["Return partition"]
    N1 --> N2
    N2 --> N3
    N3 -->|yes| N4
    N3 -->|worker lost| N5
    N5 --> N2
```

## In this project

The fixture assigns partition 7 and makes it available to another worker after the first assignment is lost. Completion removes it from further consideration.

**Counterexample.** Treating dispatch as completion empties the pending queue before the result exists, leaving nothing to reassign after failure.

[Lost_assignment_is_returned_until_acknowledged](ConcurrencyTests.cs) · [Concurrency.cs](Concurrency.cs)

## Tradeoffs

- **Benefit.** Workers can scale independently while the coordinator handles work distribution and recovery.
- **Cost.** The coordinator must track ownership, retries, and acknowledgements. Reassignment can repeat processing, so results need idempotent handling.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/master-worker/) · [Thread-Pool Executor](../110-thread-pool-executor/README.md) · [Queue-Based Load Leveling](../118-queue-based-load-leveling/README.md)
