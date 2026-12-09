# Observer

## Pattern

Observer lets a subject notify subscribers when something changes through a shared callback contract. The subject holds subscriptions, and the implementation defines how to handle observer failures.

## Use case

Use it when several in-process views need to react to the same settlement event.

## How it works

```mermaid
flowchart LR
    accTitle: Observer example
    N1["Settlement subject"]
    N2["Notify subscribers"]
    N3["Ledger observer updates balance"]
    N4["Notification observer throws"]
    N5["Report failure"]
    N1 --> N2
    N2 --> N3
    N2 --> N4
    N4 --> N5
```

## In this project

LocalObservers reports one callback failure and still delivers the change to the ledger projection, which reaches 2,000 cents available.

**Counterexample.** A direct multicast call stops after the notification callback throws. The ledger remains at the opening 10,000 cents.

[ObserverFailureCannotHideOtherObservers](SettlementTests.cs) · [Settlement.cs](Settlement.cs)

## Tradeoffs

- **Benefit.** Subscribers can be added or removed without changing the event producer.
- **Cost.** Handlers can run slow or fail, and forgotten subscriptions can retain objects. Dispatch ordering and failure isolation need explicit choices.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/observer/) · [Event Aggregator](../078-event-aggregator/README.md) · [Publish-Subscribe](../090-publish-subscribe/README.md)
