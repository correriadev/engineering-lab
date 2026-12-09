# Event Queue

## Pattern

An Event Queue buffers events so producers and consumers can run on different schedules. A bounded queue defines what happens when the producer temporarily outpaces the consumer.

## Use case

Use it for status updates whose in-process buffer should stay small while an authoritative history can be replayed.

## How it works

```mermaid
flowchart LR
    accTitle: Event Queue example
    N1["Producer"]
    N2["Retained event history"]
    N3["Offer to bounded queue"]
    N4["Consumer"]
    N5["Leave work in source for retry"]
    N1 --> N2
    N2 --> N3
    N3 -->|space available| N4
    N3 -->|full| N5
```

## In this project

A one-slot queue accepts the first event and refuses the next while full. A fresh queue can consume events again from the retained history.

**Counterexample.** Assuming a volatile queue is the only copy would lose pending work when the process restarts.

[EventQueueIsBoundedAndNeedsADurableSource](SettlementTests.cs) · [Settlement.cs](Settlement.cs)

## Tradeoffs

- **Benefit.** The queue smooths short bursts and decouples when an event is produced from when it is handled.
- **Cost.** Headroom, overflow behavior, ordering, and recovery need explicit policies. A bounded in-memory queue has no durability guarantee.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/event-queue/) · [Producer-Consumer](../107-producer-consumer/README.md) · [Queue-Based Load Leveling](../118-queue-based-load-leveling/README.md)
