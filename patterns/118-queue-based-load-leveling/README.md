# Queue-Based Load Leveling

## Pattern

Queue-Based Load Leveling absorbs bursts in a queue and lets workers process the backlog at a sustainable rate. A durable queue can preserve accepted work across worker restarts.

[Azure Architecture Center’s Queue-Based Load Leveling pattern](https://learn.microsoft.com/en-us/azure/architecture/patterns/queue-based-load-leveling)

## Use case

Use it when receipt exports arrive in batches and are allowed to finish asynchronously.

## How it works

```mermaid
flowchart LR
    accTitle: Queue-Based Load Leveling example
    N1["Incoming export jobs"]
    N2["Durable spool"]
    N3["Worker processes job"]
    N4["Acknowledge completed job"]
    N5["Load unacknowledged job"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N2 -->|worker restarts| N5
```

## In this project

The example adds two jobs to a file spool and acknowledges the first. Reopening the spool finds only the second job pending.

**Counterexample.** An in-memory queue that disappears on restart loses work that was accepted but never acknowledged.

[Restart_preserves_unacknowledged_receipt_jobs](CapacityTests.cs) · [Capacity.cs](Capacity.cs)

## Tradeoffs

- **Benefit.** Intake can continue through short processing slowdowns while the consumer operates at its own rate.
- **Cost.** Queued work is delayed, and a persistent backlog needs bounds, retries, and a policy for poison jobs. The file fixture uses a single writer.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/queue-based-load-leveling/) · [Producer-Consumer](../107-producer-consumer/README.md) · [Throttling](../121-throttling/README.md)
