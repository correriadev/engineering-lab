# Data Mapper

## Pattern

A Data Mapper moves data between stored rows and objects while allowing the storage and object representations to evolve separately.

[Martin Fowler’s enterprise application patterns catalogue](https://martinfowler.com/eaaCatalog/)

## Use case

Use it for payment records whose identifiers, integer cents, and versions must survive a save and load round trip.

## How it works

```mermaid
flowchart LR
    accTitle: Data Mapper example
    N1["Payment entry"]
    N2["Map fields to row"]
    N3["SQLite row"]
    N4["Map row to entry"]
    N5["Same identity cents and version"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N4 --> N5
```

## In this project

PaymentDao writes an Entry with 8,099 cents and reads back an equal value with the same identity, party, and version.

**Counterexample.** An integer conversion to whole reais reports 80 and discards the remaining 99 cents.

[DataMapperKeepsScaleIdentityAndVersion](PersistenceTests.cs) · [Ledger.cs](Ledger.cs)

## Tradeoffs

- **Benefit.** The mapper can protect domain types and unit conventions from storage representation details.
- **Cost.** Mapping code needs tests for round trips, precision, and schema changes. Fine-grained mapping can also increase query work.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project. The test creates its own temporary SQLite database.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/data-mapper/) · [Data Access Object (DAO)](../059-data-access-object/README.md) · [Metadata Mapping](../063-metadata-mapping/README.md)
