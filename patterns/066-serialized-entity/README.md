# Serialized Entity

## Pattern

A Serialized Entity persists a domain snapshot using an encoding with a defined schema. The reader reconstructs the domain value and can translate earlier schemas as needed.

[Martin Fowler’s enterprise application patterns catalogue](https://martinfowler.com/eaaCatalog/)

## Use case

Use it for archived reservation snapshots that must survive application or class renames.

## How it works

```mermaid
flowchart LR
    accTitle: Serialized Entity example
    N1["Stored snapshot"]
    N2["SnapshotCodec"]
    N3["Recognize field version"]
    N4["Map cents and default version"]
    N5["Read current record"]
    N1 --> N2
    N2 --> N3
    N3 -->|historical centavos| N4
    N3 -->|current cents| N5
```

## In this project

SnapshotCodec reads a historical record with a centavos field and supplies version 0. A round trip of the current record preserves all fields.

**Counterexample.** A reader that relies on an old assembly-qualified type name fails to resolve that type after a rename.

[SerializedEntityReadsPreviousSchemaAfterRename](PersistenceTests.cs) · [Ledger.cs](Ledger.cs)

## Tradeoffs

- **Benefit.** An explicit data contract allows long-lived snapshots to be read independently of runtime type names.
- **Cost.** Historical field names and defaults need ongoing compatibility tests. Updating and querying fields inside snapshots can also be more expensive.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project. The test creates its own temporary SQLite database.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/serialized-entity/) · [Metadata Mapping](../063-metadata-mapping/README.md) · [Serialized LOB](../067-serialized-lob/README.md)
