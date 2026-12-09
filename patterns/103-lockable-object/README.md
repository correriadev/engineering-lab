# Lockable Object

## Pattern

A Lockable Object serializes access to shared mutable state with a lock associated with that object. The lock only protects callers that share its scope.

## Use case

Use it to guard a balance check and reservation made by concurrent threads against the same in-memory wallet.

## How it works

```mermaid
flowchart TD
    accTitle: Lockable Object example
    N1["Concurrent reservations"]
    N2["Shared LockedAccount"]
    N3["Acquire per-instance lock"]
    N4["Check and reserve"]
    N5["Independent replica"]
    N6["Separate lock"]
    N7["Separate balance"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N5 --> N6
    N6 --> N7
```

## In this project

Several reservations race against one LockedAccount and only one succeeds. A separately constructed replica can independently accept a reservation.

**Counterexample.** Treating per-instance locks as a cross-host guard lets two independent wallets accept against the same opening balance.

[Per_instance_lock_cannot_protect_two_independent_hosts](ConcurrencyTests.cs) · [Concurrency.cs](Concurrency.cs)

## Tradeoffs

- **Benefit.** The protected check and update are easy to keep atomic within the object's lifetime.
- **Cost.** Contended locks limit concurrency, and the lock does not cross process or storage boundaries. Replicated spend decisions need a shared authority.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/lockable-object/) · [Optimistic Offline Lock](../064-optimistic-offline-lock/README.md) · [Monitor](../105-monitor/README.md)
