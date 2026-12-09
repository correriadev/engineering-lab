# Event-Based Asynchronous

## Pattern

Event-Based Asynchronous work lets a caller await a later event or completion signal. Cancellation can end an individual wait without canceling the operation that will produce the event.

## Use case

Use it when a payer stops watching a settlement while another subscriber still needs the confirmed outcome.

## How it works

```mermaid
flowchart TD
    accTitle: Event-Based Asynchronous example
    N1["Payment P1"]
    N2["SettlementFeed"]
    N3["Waiter A"]
    N4["Waiter B"]
    N5["Cancel Waiter A"]
    N6["End A's wait"]
    N7["Later settlement event"]
    N8["Waiter B receives result"]
    N1 --> N2
    N2 --> N3
    N2 --> N4
    N5 --> N6
    N7 --> N2
    N2 --> N8
```

## In this project

Canceling one wait leaves the 8,000-cent hold in place. The other wait receives the later settlement event.

**Counterexample.** Releasing funds when a subscriber loses interest makes it impossible to apply the later confirmation correctly.

[EventBasedAsyncCancelsWaitWithoutCancellingPayment](SettlementTests.cs) · [Policies.cs](Policies.cs) · [Settlement.cs](Settlement.cs)

## Tradeoffs

- **Benefit.** Watchers can keep their own timeout and cancellation boundaries while the payment continues independently.
- **Cost.** Completion needs identity matching and subscription cleanup. Operation cancellation requires a separate, explicit contract.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/event-based-asynchronous/) · [Async Method Invocation](../095-async-method-invocation/README.md) · [Promise](../108-promise/README.md)
