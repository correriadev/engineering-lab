# Commander

## Pattern

A commander coordinates steps in a workflow and tracks enough progress to choose the next action when a caller retries or a coordinator resumes.

## Use case

Use it for a settlement workflow that must remember it already sent a payment before checking the external outcome.

## How it works

```mermaid
flowchart LR
    accTitle: Commander example
    N1["Payment ID"]
    N2["Load recorded phase"]
    N3{"Already sent?"}
    N4["Send and record pending"]
    N5["Query settlement"]
    N6["Record terminal phase"]
    N1 --> N2
    N2 --> N3
    N3 -->|no| N4
    N3 -->|yes| N5
    N5 --> N6
```

## In this project

A new coordinator uses the same in-memory checkpoint map. It resumes from Pending, finds the settlement, and the test observes one send in total.

**Counterexample.** Starting every retry at the first step performs a second send.

**Scope.** Reconstruction reuses a shared in-memory checkpoint map. A crash-safe deployment needs a durable checkpoint store.

[CommanderResumesFromRecordedStep](SettlementTests.cs) · [Settlement.cs](Settlement.cs)

## Tradeoffs

- **Benefit.** Explicit progress makes work resumable and gives operators a place to inspect unresolved steps.
- **Cost.** A production checkpoint needs durable storage and an ordering policy. Remote side effects need stable identity across crash windows.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/commander/) · [Command](../074-command/README.md) · [Saga](../091-saga/README.md)
