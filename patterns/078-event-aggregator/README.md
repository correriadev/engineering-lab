# Event Aggregator

## Pattern

An Event Aggregator provides a common subscription point for events from multiple sources. It can route by event type and manage subscription lifetimes.

## Use case

Use it for a dashboard whose panels subscribe to settlement changes while open and unsubscribe when closed.

## How it works

```mermaid
flowchart LR
    accTitle: Event Aggregator example
    N1["Settlement sources"]
    N2["EventAggregator"]
    N3["Active Change subscription"]
    N4["String subscription"]
    N5["Panel closes"]
    N6["Dispose subscription"]
    N1 --> N2
    N2 --> N3
    N2 --> N4
    N5 --> N6
```

## In this project

After the previous panel unsubscribes, only the current panel handles the settlement change. An unrelated string subscription is unaffected.

**Counterexample.** Keeping old listeners registered causes one update to invoke several stale handlers.

[EventAggregatorUnsubscribesClosedPanel](SettlementTests.cs) · [Settlement.cs](Settlement.cs)

## Tradeoffs

- **Benefit.** Publishers and views can use a shared subscription interface without directly discovering each other.
- **Cost.** The aggregator can hide who handles an event. Subscription disposal and the behavior of failing handlers need an explicit contract.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/event-aggregator/) · [Observer](../087-observer/README.md) · [Publish-Subscribe](../090-publish-subscribe/README.md)
