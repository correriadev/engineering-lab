# Memento

## Pattern

Memento captures an object's state in a snapshot that can be used to restore the object's own state. The snapshot boundary determines what undo can safely affect.

## Use case

Use it to undo edits to a payment draft before the payment becomes an external commitment.

## How it works

```mermaid
flowchart TD
    accTitle: Memento example
    N1["Payment draft"]
    N2["Save memento"]
    N3["Edit recipient"]
    N4["Saved memento"]
    N5["Restore draft fields"]
    N6["Settlement ledger"]
    N7["Separate financial state"]
    N1 --> N2
    N2 --> N3
    N4 --> N5
    N6 --> N7
```

## In this project

Restoring the saved draft returns its recipient to B. The example also observes that restoring a local balance to 10,000 cents leaves the external view at 2,000 cents.

**Counterexample.** Using local undo to represent reversal of a settled payment makes the two sides disagree about the available balance.

[MementoRestoresOnlyTheUnsubmittedDraft](SettlementTests.cs) · [Settlement.cs](Settlement.cs)

## Tradeoffs

- **Benefit.** The draft can offer undo without exposing its internal editing state to callers.
- **Cost.** Snapshots consume storage and can become stale. Reversing external effects requires a separately authorized operation.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/memento/) · [Immutable](../016-immutable/README.md) · [Saga](../091-saga/README.md)
