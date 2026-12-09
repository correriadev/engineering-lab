# Servant

## Pattern

A servant provides a common operation for multiple object types that expose the data it needs. The service capability lives in the servant and is applied to objects passed as arguments.

## Use case

Use it to mask identifiers in both outgoing and refund receipts using their shared identity interface.

## How it works

```mermaid
flowchart LR
    accTitle: Servant example
    N1["Outgoing receipt"]
    N2["Receipt identity contract"]
    N3["Refund receipt"]
    N4["ReceiptPrivacy mask"]
    N5["Display value"]
    N1 --> N2
    N3 --> N2
    N2 --> N4
    N4 --> N5
```

## In this project

ReceiptPrivacy masks both types to their last three digits with the same rule.

**Counterexample.** A rendering helper that also reserves one cent modifies financial state for an operation that only needs a masked identifier.

[One_masking_servant_formats_two_receipt_types_without_modifying_finances](CompositionTests.cs) · [Composition.cs](Composition.cs)

## Tradeoffs

- **Benefit.** A single helper can provide consistent behavior without adding it to each receipt class.
- **Cost.** A servant can acquire too much access if its input contract is broad. Keep operations close to the data they actually need.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/servant/) · [Delegation](../151-delegation/README.md) · [View Helper](../193-view-helper/README.md)
