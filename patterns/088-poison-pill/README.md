# Poison Pill

## Pattern

A poison pill is a control message in a work queue that tells a consumer to stop. Where it lands relative to accepted work determines which work is drained.

## Use case

Use it for an export worker that must process submitted jobs before shutting down.

## How it works

```mermaid
flowchart LR
    accTitle: Poison Pill example
    N1["Close admission"]
    N2["Queue stop after accepted jobs"]
    N3["Process P1"]
    N4["Process P2"]
    N5["Read stop and exit"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N4 --> N5
```

## In this project

The worker drains P1 and P2 and rejects P3 after closure. A stop item placed between P1 and P2 leaves P2 behind.

**Counterexample.** Enqueuing the sentinel without first closing admission lets accepted work appear behind the stop marker.

[PoisonPillDrainsAcceptedWorkBeforeStopping](SettlementTests.cs) · [Settlement.cs](Settlement.cs)

## Tradeoffs

- **Benefit.** Shutdown can use the same ordered queue as regular work and preserve work accepted before the boundary.
- **Cost.** Multiple consumers may need separate stop signals, and an unresponsive consumer still needs a timeout or cancellation strategy.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/poison-pill/) · [Event Queue](../081-event-queue/README.md) · [Producer-Consumer](../107-producer-consumer/README.md)
