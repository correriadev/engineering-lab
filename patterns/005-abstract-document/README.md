# Abstract Document

## Pattern

Abstract Document defines a small document interface for data with optional fields. Typed accessors over the underlying property map let readers handle changes to the document shape.

## Use case

Use it to extend a receipt with channel metadata while continuing to read receipts created before that field existed.

## How it works

```mermaid
flowchart LR
    accTitle: Abstract Document example
    N1["Stored receipt"]
    N2["ReceiptDocument"]
    N3["Required Money field"]
    N4["Optional channel accessor"]
    N5["Value or absent"]
    N1 --> N2
    N2 --> N3
    N2 --> N4
    N4 --> N5
```

## In this project

The older receipt returns null for its missing channel. The newer receipt supplies the channel through a typed accessor, and both keep the amount as Money.

**Counterexample.** When the amount lives in a raw property map, a text value such as 8000 can reach a money operation and fail at the cast.

[AbstractDocumentReadsOlderReceipt](InitiationTests.cs) · [Initiation.cs](Initiation.cs)

## Tradeoffs

- **Benefit.** Readers can share a small stable core and independently opt into newer attributes.
- **Cost.** A flexible map delays some failures to runtime. Required invariants and property types need validation at the document boundary.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/abstract-document/) · [Property](../020-property/README.md) · [Tolerant Reader](../055-tolerant-reader/README.md)
