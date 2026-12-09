# Event-Driven Architecture

## Pattern

Event-Driven Architecture organizes reactions around events that communicate completed facts. Consumers decide independently how to respond to those facts.

## Use case

Use it for a settlement that updates a statement and sends an optional notification through separate consumers.

## How it works

```mermaid
flowchart LR
    accTitle: Event-Driven Architecture example
    N1["Settlement fact"]
    N2["Topic"]
    N3["Ledger consumer"]
    N4["Update statement"]
    N5["Notice consumer"]
    N6["Send notification"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N2 --> N5
    N5 --> N6
```

## In this project

The in-memory topic delivers the change to ledger and notice queues. The statement reaches 2,000 cents even when the notification handler throws.

**Counterexample.** Putting the notification call before the ledger update in one synchronous operation leaves the statement unchanged when the notice fails.

[EventDrivenPaymentSurvivesNoticeFailure](SettlementTests.cs) · [Settlement.cs](Settlement.cs)

## Tradeoffs

- **Benefit.** Consumers can evolve or fail independently when the delivery and execution boundaries support it.
- **Cost.** Asynchronous flows need deliberate delivery, ordering, retries, and observability. Readers may see stale state while a consumer catches up.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/event-driven-architecture/) · [Transactional Outbox](../003-outbox/README.md) · [Publish-Subscribe](../090-publish-subscribe/README.md)
