# Property

## Pattern

The Property pattern models optional attributes as named entries. A typed key associates a name with an expected value type so retrieval detects mismatches at the property boundary.

## Use case

Use it for receipt metadata such as a delivery channel whose set of attributes may grow independently of core payment fields.

## How it works

```mermaid
flowchart LR
    accTitle: Property example
    N1["Typed property key"]
    N2["ReceiptProperties"]
    N3{"Name and type match?"}
    N4["Return typed value"]
    N5["Missing key or type error"]
    N1 --> N2
    N2 --> N3
    N3 -->|yes| N4
    N3 -->|no| N5
```

## In this project

ReceiptProperties retrieves the app channel with a string key. A misspelled name and a key that expects a number both fail explicitly.

**Counterexample.** An untyped map accepts a Boolean under the cents key and fails when money code casts the value.

[PropertyTracksKeyAndExtensionType](InitiationTests.cs) · [Initiation.cs](Initiation.cs)

## Tradeoffs

- **Benefit.** Metadata can extend without changing the document type, while accessors define expectations for named values.
- **Cost.** Names still form a schema and need governance. Missing values and incompatible changes require runtime handling.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/property/) · [Abstract Document](../005-abstract-document/README.md) · [Metadata Mapping](../063-metadata-mapping/README.md)
