# Serialized LOB

## Pattern

A serialized large object stores a document as one encoded value. Fields that need filtering or indexing can be stored separately as projections of the document.

[Martin Fowler’s enterprise application patterns catalogue](https://martinfowler.com/eaaCatalog/)

## Use case

Use it for reconciliation documents that are usually loaded whole but are also searched by status.

## How it works

```mermaid
flowchart LR
    accTitle: Serialized LOB example
    N1["Document write"]
    N2["Serialized payload"]
    N3["Searchable status"]
    N4["Status query"]
    N5["Matching document ID"]
    N6["Load payload"]
    N1 --> N2
    N1 --> N3
    N4 --> N3
    N3 --> N5
    N5 --> N6
```

## In this project

A status query returns P36. The scan returns the same document after parsing all 75 payloads in the fixture.

**Counterexample.** Keeping status only inside the serialized payload forces this example to parse every document to find the match.

**Scope.** The example compares the result and number of payloads parsed. Timing depends on the storage engine and workload.

[SerializedLobNeedsSeparateSearchableFields](PersistenceTests.cs) · [Ledger.cs](Ledger.cs)

## Tradeoffs

- **Benefit.** A separate query field can reduce the amount of document parsing for common lookups.
- **Cost.** The payload and projected fields can drift unless writes synchronize them. Additional projections also consume storage and write effort.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project. The test creates its own temporary SQLite database.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/serialized-lob/) · [Serialized Entity](../066-serialized-entity/README.md) · [Partial Response](../187-partial-response/README.md)
