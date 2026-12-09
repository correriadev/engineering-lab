# Collection Pipeline

## Pattern

A collection pipeline applies a sequence of operations to transform and aggregate a collection. Each stage has a defined result that is passed to the next.

## Use case

Use it to remove redeliveries, calculate signed amounts, and group a settlement statement by account.

## How it works

```mermaid
flowchart LR
    accTitle: Collection Pipeline example
    N1["Settlement rows"]
    N2["Remove duplicate identities"]
    N3["Group by account"]
    N4["Sum signed amounts"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
```

## In this project

The closing pipeline preserves distinct payment IDs with equal amounts and returns a net of 14,000 cents for account A.

**Counterexample.** Removing duplicates by numeric amount collapses two independent payments and gives a net of 6,000 cents.

[Distinct_identity_preserves_independent_equal_amounts](ClosingTests.cs) · [Closing.cs](Closing.cs)

## Tradeoffs

- **Benefit.** Named stages make the transformation easier to review, and callers can test or replace one stage at a time.
- **Cost.** Stage order and keys determine the result. Repeated enumeration or materialization can add cost on large collections.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/collection-pipeline/) · [Filterer](../033-filterer/README.md) · [MapReduce](../132-map-reduce/README.md)
