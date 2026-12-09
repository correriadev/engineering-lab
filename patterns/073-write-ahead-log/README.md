# Write-Ahead Log

## Pattern

A Write-Ahead Log appends a record of an intended change and makes it durable before updating derived state. Recovery reads journaled records to reconstruct the effect after an interruption.

## Use case

Use it when a local reconciliation worker must recover accepted entries if it stops between a write and updating its projection.

## How it works

```mermaid
flowchart LR
    accTitle: Write-Ahead Log example
    N1["Incoming entry"]
    N2["Append journal record"]
    N3["Flush"]
    N4["Update projection"]
    N5["Reopen journal"]
    N6["Recover durable entry"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N3 -->|interruption| N5
    N5 --> N6
```

## In this project

The exercise interrupts the writer after the journal flush. A fresh FileJournal instance recovers the 8,000-cent entry.

**Counterexample.** Clearing volatile writes after a simulated restart loses the unjournaled entry.

**Scope.** The file fixture recovers a complete flushed entry. Partial writes and media failures require additional recovery handling.

[WriteAheadLogRecoversAfterFlushBeforeProjection](PersistenceTests.cs) · [Ledger.cs](Ledger.cs)

## Tradeoffs

- **Benefit.** Durable records preserve recoverable intent even when the derived state lags.
- **Cost.** Flushing adds I/O latency, and a real journal needs handling for torn writes, duplicate replay, and retention or compaction.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project. The test creates its own temporary SQLite database.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/write-ahead-log/) · [Event Sourcing](../082-event-sourcing/README.md) · [Queue-Based Load Leveling](../118-queue-based-load-leveling/README.md)
