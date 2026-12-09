# Event Sourcing

## Pattern

Event Sourcing treats an ordered event history as the source of truth for state. A replay applies recorded state changes to rebuild a projection or aggregate.

## Use case

Use it to reconstruct a payment statement and explain how its current balance follows from earlier facts.

## How it works

```mermaid
flowchart LR
    accTitle: Event Sourcing example
    N1["Recorded payment history"]
    N2["Replay state transitions"]
    N3["Ledger projection"]
    N4["Opening balance"]
    N5["Rebuilt available balance"]
    N1 --> N2
    N2 --> N3
    N4 --> N2
    N3 --> N5
```

## In this project

Replaying the fixture's history from a 10,000-cent opening balance rebuilds a 1,000-cent available balance.

**Counterexample.** An effectful replay calls the external transfer path twice for P1 instead of only rebuilding state from the stored facts.

[EventSourcingRebuildsStateWithoutNewTransfer](SettlementTests.cs) · [Settlement.cs](Settlement.cs)

## Tradeoffs

- **Benefit.** The event history supports replay, audit, and new projections from the same input.
- **Cost.** Event evolution, replay cost, idempotency, and snapshot policy need design. Replay handlers should isolate any effects that belong to live processing.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/event-sourcing/) · [Write-Ahead Log](../073-write-ahead-log/README.md) · [Command Query Responsibility Segregation (CQRS)](../075-command-query-responsibility-segregation/README.md)
