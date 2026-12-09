# Filterer

## Pattern

A filterer exposes filtering as an operation on a collection abstraction. It returns another collection of the same kind, so filtering leaves the original available for independent queries.

## Use case

Use it for reconciliation rows that multiple screens filter by participant, date, or other criteria.

## How it works

```mermaid
flowchart LR
    accTitle: Filterer example
    N1["Base divergence set"]
    N2["Filter by participant"]
    N3["Participant view"]
    N4["Filter by date"]
    N5["Date view"]
    N1 --> N2
    N2 --> N3
    N1 --> N4
    N4 --> N5
```

## In this project

The original divergence set independently produces one result for participant A and one result after the chosen date.

**Counterexample.** Removing non-A rows from a shared list makes the later date query lose its matching row.

[FiltererPreservesBaseSetForIndependentQueries](PolicyTests.cs) · [Policies.cs](Policies.cs)

## Tradeoffs

- **Benefit.** Independent views avoid order-dependent queries and keep domain-specific collection operations available.
- **Cost.** Materializing each filtered result can allocate and scan repeatedly. A large backing dataset may need query pushdown or lazy evaluation.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/filterer/) · [Collection Pipeline](../123-collection-pipeline/README.md) · [Iterator](../131-iterator/README.md)
