# Microservices Log Aggregation

## Pattern

Log aggregation collects operational records from multiple components into a common searchable view. Correlation fields identify the operation each entry belongs to.

## Use case

Use it to reconstruct a payment's path through an API and worker when multiple payments generate events at the same timestamp.

## How it works

```mermaid
flowchart LR
    accTitle: Microservices Log Aggregation example
    N1["API events with payment ID"]
    N2["Aggregated log"]
    N3["Worker events with payment ID"]
    N4["Filter by payment ID"]
    N5["One payment history"]
    N1 --> N2
    N3 --> N2
    N2 --> N4
    N4 --> N5
```

## In this project

Filtering by payment P1 returns its API and worker entries even though three log records share tick 7.

**Counterexample.** Selecting only by timestamp includes a record from another payment.

[Concurrent_payments_with_identical_times_have_separate_histories](TopologyTests.cs) · [Topology.cs](Topology.cs)

## Tradeoffs

- **Benefit.** A shared query boundary can reconstruct histories across components and help find failures.
- **Cost.** Log ingestion, retention, and correlation conventions need operational ownership. Missing fields and clock differences can make a history incomplete.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/microservices-log-aggregation/) · [Health Check](../140-health-check/README.md) · [Microservices Distributed Tracing](../143-microservices-distributed-tracing/README.md)
