# Producer-Consumer

## Pattern

Producer-Consumer joins independently scheduled producers and consumers through a queue. A capacity limit gives the producer a defined result when the consumer cannot keep up.

## Use case

Use it for receipt jobs produced by payment handling and drained by another worker.

## How it works

```mermaid
flowchart LR
    accTitle: Producer-Consumer example
    N1["Producer"]
    N2["Bounded channel"]
    N3["Consumer"]
    N4["Producer observes full result"]
    N5["Free slot"]
    N6["Producer can submit again"]
    N1 --> N2
    N2 --> N3
    N2 -->|full| N4
    N3 --> N5
    N5 --> N6
```

## In this project

A one-slot channel accepts job 7, refuses an immediate write of job 8 while full, and accepts job 8 after the consumer reads job 7.

**Counterexample.** An unbounded channel accepts both writes immediately and can keep accumulating work under sustained imbalance.

[Producer_must_wait_for_consumer_capacity](ConcurrencyTests.cs)

## Tradeoffs

- **Benefit.** Producers and consumers can be tested and tuned independently within the queue contract.
- **Cost.** Capacity, ownership, closure, and the policy for full queues must be designed deliberately.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/producer-consumer/) · [Event Queue](../081-event-queue/README.md) · [Backpressure](../112-backpressure/README.md)
