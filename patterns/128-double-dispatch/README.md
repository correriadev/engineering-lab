# Double Dispatch

## Pattern

Double Dispatch selects behavior using two runtime types by dispatching through both objects. The first dispatch identifies the element and the second selects an operation for that element type.

## Use case

Use it when computing different analyses for the same refund, such as net balance and gross transaction volume.

## How it works

```mermaid
flowchart LR
    accTitle: Double Dispatch example
    N1["Refund element"]
    N2["Accept selected analysis"]
    N3["Net for refund"]
    N4["Negative cents"]
    N5["Gross volume for refund"]
    N6["Positive cents"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N2 --> N5
    N5 --> N6
```

## In this project

The refund contributes minus 2,000 cents to Net and plus 2,000 cents to GrossVolume.

**Counterexample.** An operation that reads a generic unsigned amount loses the meaning of a refund for net calculations.

[Movement_and_analysis_types_change_the_computed_value](ClosingTests.cs) · [Closing.cs](Closing.cs)

## Tradeoffs

- **Benefit.** Type-specific behavior remains explicit while callers can work through shared element and operation interfaces.
- **Cost.** The combination surface grows when new element or operation types are added. Simple cases may need less dispatch machinery.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/double-dispatch/) · [Acyclic Visitor](../122-acyclic-visitor/README.md) · [Visitor](../136-visitor/README.md)
