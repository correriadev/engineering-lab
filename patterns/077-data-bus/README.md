# Data Bus

## Pattern

A Data Bus carries shared messages between producers and readers through a common interface. Messages need a stable representation so one consumer's behavior cannot change the fact observed by another.

## Use case

Use it to send a settlement record to both a ledger projection and a reconciliation exporter.

## How it works

```mermaid
flowchart LR
    accTitle: Data Bus example
    N1["Settlement producer"]
    N2["ReconciliationBus"]
    N3["Ledger reader"]
    N4["Export reader"]
    N1 --> N2
    N2 --> N3
    N2 --> N4
```

## In this project

The bus identifies both subscribers and delivers the immutable 8,000-cent change to each.

**Counterexample.** Sharing a mutable dictionary lets one reader set the amount to zero before another reader sees it.

[DataBusDeliversImmutableNoticeAndIdentifiesReaders](SettlementTests.cs) · [Settlement.cs](Settlement.cs)

## Tradeoffs

- **Benefit.** Adding readers can leave the publishing interface stable while preserving the same event payload across consumers.
- **Cost.** The shared bus needs ownership, failure semantics, and a policy for payload evolution. An in-process bus alone offers no durable delivery.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/data-bus/) · [Observer](../087-observer/README.md) · [Publish-Subscribe](../090-publish-subscribe/README.md)
