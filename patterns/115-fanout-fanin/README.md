# Fan-Out/Fan-In

## Pattern

Fan-Out/Fan-In sends work to independent sources concurrently and joins their outcomes. The join contract defines how to represent partial results and failures.

## Use case

Use it to reconcile several payment participants while identifying which sources are absent from a partial close.

## How it works

```mermaid
flowchart LR
    accTitle: Fan-Out/Fan-In example
    N1["Close request"]
    N2["Fan out"]
    N3["Source A subtotal"]
    N4["Source B failure"]
    N5["Join subtotal and missing sources"]
    N1 --> N2
    N2 --> N3
    N2 --> N4
    N3 --> N5
    N4 --> N5
```

## In this project

The fixture returns an 8,000-cent subtotal and identifies source B as missing.

**Counterexample.** Treating a failed source as zero produces the same numeric subtotal while hiding that the close is incomplete.

[Partial_close_identifies_missing_source](CapacityTests.cs) · [Capacity.cs](Capacity.cs)

## Tradeoffs

- **Benefit.** Independent calls can make progress concurrently, and a structured join preserves coverage information.
- **Cost.** Fan-out increases concurrency load. Deadlines, cancellation, and partial result semantics must be coordinated at the join.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/fanout-fanin/) · [Fork/Join](../099-fork-join/README.md) · [Microservices Aggregator](../178-microservices-aggregrator/README.md)
