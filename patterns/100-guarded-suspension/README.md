# Guarded Suspension

## Pattern

Guarded Suspension waits until a condition makes an operation possible. In this exercise a channel coordinates readiness without retaining the account lock during the wait.

## Use case

Use it when reconciliation should suspend until a page becomes available while unrelated account operations continue.

## How it works

```mermaid
flowchart LR
    accTitle: Guarded Suspension example
    N1["Try channel read"]
    N2{"Item ready?"}
    N3["Consume item"]
    N4["Suspend without account lock"]
    N5["Item arrives or wait is canceled"]
    N1 --> N2
    N2 -->|yes| N3
    N2 -->|no| N4
    N4 --> N5
```

## In this project

The pending channel read leaves the semaphore available for another caller. Canceling the read completes it with cancellation.

**Counterexample.** An implementation that holds the account semaphore during the wait makes another acquisition fail.

[Waiting_reader_does_not_hold_the_account_lock_and_can_cancel](ConcurrencyTests.cs)

## Tradeoffs

- **Benefit.** The consumer can wait without spinning or occupying a lock needed by unrelated work.
- **Cost.** The condition, wait lifetime, and wakeups need careful coordination. Include cancellation and recheck conditions when using lower-level signaling.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/guarded-suspension/) · [Monitor](../105-monitor/README.md) · [Producer-Consumer](../107-producer-consumer/README.md)
