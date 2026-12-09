# Metadata Mapping

## Pattern

Metadata Mapping defines how different source fields map to a stable domain field. Mapping rules can handle stored records from several schema versions.

[Martin Fowler’s enterprise application patterns catalogue](https://martinfowler.com/eaaCatalog/)

## Use case

Use it during a migration that introduces an external identifier field while historical rows still use the old identifier column.

## How it works

```mermaid
flowchart LR
    accTitle: Metadata Mapping example
    N1["Wire row"]
    N2{"New external identifier present?"}
    N3["Use external_id"]
    N4["Use old_id"]
    N5["Canonical identifier"]
    N1 --> N2
    N2 -->|yes| N3
    N2 -->|no| N4
    N3 --> N5
    N4 --> N5
```

## In this project

The SQL projection uses the new external identifier when present and falls back to the historical value. Both E1 and E2 appear in the result.

**Counterexample.** Reading only the new column finds just one populated identifier and leaves the older row uncorrelated.

[MetadataMappingRetainsHistoricalExternalId](PersistenceTests.cs) · [Ledger.cs](Ledger.cs)

## Tradeoffs

- **Benefit.** A central mapping keeps backward-compatible reading rules consistent.
- **Cost.** Fallback precedence and null behavior need explicit tests. Old mappings add complexity and must be kept for as long as old data remains readable.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project. The test creates its own temporary SQLite database.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/metadata-mapping/) · [Data Mapper](../060-data-mapper/README.md) · [Serialized Entity](../066-serialized-entity/README.md)
