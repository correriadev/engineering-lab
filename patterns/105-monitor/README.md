# Monitor

## Pattern

A monitor combines a lock around shared state with a condition that callers can wait on. Signaling wakes a waiter, which must recheck the condition under the lock before consuming.

[Pattern-Oriented Software Architecture on concurrency](https://www.dre.vanderbilt.edu/~schmidt/POSA/POSA2/conc-patterns.html)

## Use case

Use it for a queue of reconciliation pages where several readers react to the same readiness signal.

## How it works

```mermaid
flowchart TD
    accTitle: Monitor example
    N1["Reader"]
    N2["Acquire monitor lock"]
    N3{"Page available?"}
    N4["Dequeue one page"]
    N5["Wait or return timeout"]
    N6["Producer"]
    N7["Add page and signal monitor"]
    N1 --> N2
    N2 --> N3
    N3 -->|yes| N4
    N3 -->|no| N5
    N6 --> N7
```

## In this project

One PageMonitor read retrieves page 7. A second immediate read fails because there is no second page.

**Counterexample.** Treating a previously observed signal as permission to dequeue twice leads to an empty-queue exception.

[Two_waiters_cannot_consume_one_notification_twice](ConcurrencyTests.cs) · [Concurrency.cs](Concurrency.cs)

## Tradeoffs

- **Benefit.** The condition check and the state change can happen atomically.
- **Cost.** Monitor code needs disciplined lock ownership and wait behavior. Contention, timeouts, and wakeup strategy affect fairness.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/monitor/) · [Guarded Suspension](../100-guarded-suspension/README.md) · [Lockable Object](../103-lockable-object/README.md)
