# Lazy Loading

## Pattern

Lazy Loading postpones retrieving related data until an operation requests it. The caller can create lightweight references and pay the loading cost only for those it uses.

[Martin Fowler’s enterprise application patterns catalogue](https://martinfowler.com/eaaCatalog/)

## Use case

Use it for a payment list where opening an entry reveals details and most entries are never expanded.

## How it works

```mermaid
flowchart LR
    accTitle: Lazy Loading example
    N1["Query payment IDs"]
    N2["Create lazy entries"]
    N3["Read selected entry"]
    N4["Load one detail row"]
    N5["Reuse loaded entry"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N4 --> N5
```

## In this project

Creating 100 lazy entries adds zero detail queries. Accessing one entry adds a single read.

**Counterexample.** Eagerly loading all 100 detail rows performs 100 more queries in the fixture even if only one entry is needed.

**Scope.** The query counter measures SQLite reads for the fixture. The earlier ID-list query is the baseline.

[LazyLoadingAvoidsOneDatabaseReadPerListItem](PersistenceTests.cs) · [Ledger.cs](Ledger.cs)

## Tradeoffs

- **Benefit.** It avoids unnecessary work for sparse access and can shorten the initial operation.
- **Cost.** Repeated access across the entire collection can produce many individual reads. Batching or eager loading can fit workflows that know they need all rows.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project. The test creates its own temporary SQLite database.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/lazy-loading/) · [Virtual Proxy](../056-virtual-proxy/README.md) · [Partial Response](../187-partial-response/README.md)
