# Composite

## Pattern

Composite organizes leaves and containers under a common interface so callers can traverse a tree uniformly. A batch can contain movements as well as other batches.

## Use case

Use it for a statement that groups movements by file and day while retaining a single close operation.

## How it works

```mermaid
flowchart TD
    accTitle: Composite example
    N1["Root batch"]
    N2["Nested batch A"]
    N3["Payment leaf"]
    N4["Nested batch B"]
    N5["Refund leaf"]
    N6["Close by movement identity"]
    N7["Net total"]
    N1 --> N2
    N2 --> N3
    N1 --> N4
    N4 --> N3
    N4 --> N5
    N3 --> N6
    N6 --> N7
    N5 --> N6
```

## In this project

A repeated nested batch includes the same 8,000-cent payment twice. Closing by movement identity and applying the 2,000-cent refund gives a net of 6,000 cents.

**Counterexample.** Summing every leaf occurrence without checking identity counts the repeated credit twice and yields 14,000 cents.

[Nested_batch_cannot_charge_same_payment_twice](ClosingTests.cs) · [Closing.cs](Closing.cs)

## Tradeoffs

- **Benefit.** The same traversal works for one movement, a batch, or nested batches.
- **Cost.** Composition needs rules for sharing, cycles, and identity. Some aggregate operations have different invariants from leaf operations.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/composite/) · [Collection Pipeline](../123-collection-pipeline/README.md) · [MapReduce](../132-map-reduce/README.md)
