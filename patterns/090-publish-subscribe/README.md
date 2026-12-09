# Publish-Subscribe

## Pattern

Publish-Subscribe sends an event to each subscribed consumer through a topic or fan-out mechanism. Each subscription controls its own consumption of those published messages.

[Publish-Subscribe Channel from Enterprise Integration Patterns](https://www.enterpriseintegrationpatterns.com/patterns/messaging/PublishSubscribeChannel.html)

## Use case

Use it when receipt generation and audit both need every settlement notification.

## How it works

```mermaid
flowchart LR
    accTitle: Publish-Subscribe example
    N1["Settlement producer"]
    N2["Topic"]
    N3["Receipt subscription"]
    N4["Receipt reader"]
    N5["Audit subscription"]
    N6["Audit reader"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N2 --> N5
    N5 --> N6
```

## In this project

Receipt and audit subscribers each dequeue the same settlement event from their separate backlogs.

**Counterexample.** With one shared work queue, the first dequeue consumes the only copy and the other reader has no message.

[PublishSubscribeGivesEachConsumerItsOwnBacklog](SettlementTests.cs) · [Settlement.cs](Settlement.cs)

## Tradeoffs

- **Benefit.** The publisher can add subscribers independently, with each reader progressing at its own pace.
- **Cost.** Slow readers can accumulate backlogs. Ordering, redelivery, retention, and new-subscriber behavior require a clear topic contract.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/publish-subscribe/) · [Data Bus](../077-data-bus/README.md) · [Event-Driven Architecture](../080-event-driven-architecture/README.md)
