# Backpressure

## Pattern

Backpressure sends a capacity constraint upstream. A producer slows or suspends when a downstream buffer is full and resumes when space becomes available.

## Use case

Use it to pace receipt generation against a slower exporter with a small bounded backlog.

## How it works

```mermaid
flowchart LR
    accTitle: Backpressure example
    N1["Producer"]
    N2["Bounded receipt backlog"]
    N3["Exporter"]
    N4["Suspend write"]
    N5["Free slot"]
    N6["Resume suspended write"]
    N1 --> N2
    N2 --> N3
    N2 -->|full| N4
    N3 --> N5
    N5 --> N6
```

## In this project

Adding job 2 waits while job 1 occupies the only slot. Reading job 1 frees capacity, and the producer can finish adding job 2.

**Counterexample.** An unchecked queue accepts a burst of 1,000 items without making the source slow down.

[Blocked_writer_resumes_only_when_a_slot_opens](CapacityTests.cs) · [Capacity.cs](Capacity.cs)

## Tradeoffs

- **Benefit.** Demand is limited at the boundary, keeping the backlog within its configured capacity.
- **Cost.** Waiting increases latency and can tie up resources upstream. Cancellation and full-buffer policies need to propagate across the whole path.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/backpressure/) · [Producer-Consumer](../107-producer-consumer/README.md) · [Throttling](../121-throttling/README.md)
