# Fork/Join

## Pattern

Fork/Join splits work into separate tasks and combines their results at a join. The partition and join rules determine whether each input is counted exactly once.

## Use case

Use it to total independent partitions of a statement before combining their subtotals.

## How it works

```mermaid
flowchart TD
    accTitle: Fork/Join example
    N1["Statement rows"]
    N2["Fork at boundary"]
    N3["Left half-open range"]
    N4["Left subtotal"]
    N5["Right half-open range"]
    N6["Right subtotal"]
    N7["Join totals"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N2 --> N5
    N5 --> N6
    N4 --> N7
    N6 --> N7
```

## In this project

ParallelClose returns 9,000 cents for the three-row fixture. Its half-open partitions cover the inputs without overlapping at the split.

**Counterexample.** Overlapping the two ranges counts the boundary row twice and changes the total to 8,000 cents in this fixture.

[Joining_half_open_chunks_does_not_double_count_the_boundary](ConcurrencyTests.cs) · [Concurrency.cs](Concurrency.cs)

## Tradeoffs

- **Benefit.** Independent pieces can be dispatched concurrently and combined by a small reduction.
- **Cost.** Partitioning, scheduling, and joining cost work. Overlap, skew, or a non-associative join can give incorrect results or poor scaling.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/fork-join/) · [Fan-Out/Fan-In](../115-fanout-fanin/README.md) · [MapReduce](../132-map-reduce/README.md)
