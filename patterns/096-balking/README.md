# Balking

## Pattern

Balking refuses an operation immediately when its precondition is false. For a running batch, the admission check can reject a duplicate instead of queueing redundant work.

## Use case

Use it when starting the same close batch twice would repeat work, while different batches can run independently.

## How it works

```mermaid
flowchart LR
    accTitle: Balking example
    N1["Start batch"]
    N2{"Batch key already running?"}
    N3["Refuse duplicate"]
    N4["Start and retain key"]
    N5["Release key when finished"]
    N1 --> N2
    N2 -->|yes| N3
    N2 -->|no| N4
    N4 --> N5
```

## In this project

BatchAdmissions rejects the second start for day/1, admits day/2, and allows day/1 again after it finishes.

**Counterexample.** Using only the day as the admission key makes distinct batches collide.

[Refusal_is_scoped_to_the_running_batch](ConcurrencyTests.cs) · [Concurrency.cs](Concurrency.cs)

## Tradeoffs

- **Benefit.** The caller gets immediate feedback and the system avoids accumulating duplicate requests.
- **Cost.** The rejection must be meaningful to the caller. Key granularity and cleanup after failure determine whether later work can proceed.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/balking/) · [Backpressure](../112-backpressure/README.md) · [Load Shedding](../117-microservices-load-shedding/README.md)
