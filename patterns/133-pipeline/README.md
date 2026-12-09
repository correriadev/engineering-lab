# Pipeline

## Pattern

A pipeline passes data through stages with defined input and output contracts. It can withhold publication until validation and computation of the complete input have succeeded.

## Use case

Use it for a close that must parse every statement row before publishing a final net result.

## How it works

```mermaid
flowchart LR
    accTitle: Pipeline example
    N1["Raw statement"]
    N2["Parse all rows"]
    N3["Compute signed total"]
    N4["Publish complete close"]
    N5["Return error without publication"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N2 -->|malformed row| N5
```

## In this project

The staged importer encounters a malformed last row and publishes nothing.

**Counterexample.** Streaming partial totals directly to the publisher emits 8,000 and 6,000 cents before the invalid row fails.

[Malformed_last_row_cannot_publish_an_incomplete_close](ClosingTests.cs) · [Closing.cs](Closing.cs)

## Tradeoffs

- **Benefit.** Stages can be tested independently, and a final publication boundary keeps partially validated data away from readers.
- **Cost.** Batch validation can delay output or require buffering. Streaming pipelines need a different policy for partial progress and failures.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/pipeline/) · [Function Composition](../034-function-composition/README.md) · [Collection Pipeline](../123-collection-pipeline/README.md)
