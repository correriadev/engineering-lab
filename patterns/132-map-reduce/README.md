# MapReduce

## Pattern

MapReduce maps input records to keyed contributions and reduces the grouped values. Keys need to meet the correctness rule across partition boundaries.

## Use case

Use it to close a large settlement statement whose redelivered payment can occur in a different partition from its original.

## How it works

```mermaid
flowchart TD
    accTitle: MapReduce example
    N1["Rows"]
    N2["Map partitions"]
    N3["Group by payment ID across partitions"]
    N4["Deduplicate and reduce"]
    N5["Net total"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N4 --> N5
```

## In this project

Grouping by logical payment identity across partitions produces a net of 14,000 cents for the fixture.

**Counterexample.** Deduplicating only inside each chunk and adding the chunk totals counts a redelivery twice and yields 22,000 cents.

[Cross_partition_retries_count_as_one_payment](ClosingTests.cs) · [Closing.cs](Closing.cs)

## Tradeoffs

- **Benefit.** Independent mapping work can run in parallel, with the reduction defining how results are combined.
- **Cost.** Cross-partition grouping costs memory or data movement, and skewed keys can limit parallelism. Reduction needs deterministic handling of duplicate and conflicting records.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/map-reduce/) · [Fork/Join](../099-fork-join/README.md) · [Collection Pipeline](../123-collection-pipeline/README.md)
