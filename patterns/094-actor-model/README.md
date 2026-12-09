# Actor Model

## Pattern

An actor owns its state and changes it by handling messages. If the state must survive actor reconstruction, the implementation can journal committed messages and recover from them.

## Use case

Use it for a payment account whose operations must be serialized and whose accepted reservations must survive a restart.

## How it works

```mermaid
flowchart LR
    accTitle: Actor Model example
    N1["Account command"]
    N2["JournalAccount"]
    N3["Commit entry to file journal"]
    N4["File journal"]
    N5["Recreate actor"]
    N6["Recovered available balance"]
    N1 --> N2
    N2 --> N3
    N4 --> N5
    N5 --> N6
```

## In this project

JournalAccount reserves 8,000 cents from 10,000. A new actor reads the same file journal and recovers 2,000 cents available.

**Counterexample.** Recreating an account backed only by volatile state loses the earlier reservation.

**Scope.** The fixture calls the actor directly and uses a real file journal. Its assertion covers state recovery.

[Restart_rebuilds_account_from_committed_messages](ConcurrencyTests.cs) · [Concurrency.cs](Concurrency.cs)

## Tradeoffs

- **Benefit.** State ownership and message ordering are explicit, and a journal can make recovery reproducible.
- **Cost.** Per-actor messaging introduces backlogs, failure behavior, and persistence concerns. Work that spans multiple actors needs separate coordination.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/actor-model/) · [Write-Ahead Log](../073-write-ahead-log/README.md) · [Active Object](../093-active-object/README.md)
