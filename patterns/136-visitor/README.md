# Visitor

## Pattern

Visitor puts an operation in a separate object that can visit the different element types of a structure. Each element dispatches to the visitor operation for its own type.

## Use case

Use it to compute a financial audit across credits and refunds while keeping aggregation code outside the movement records.

## How it works

```mermaid
flowchart LR
    accTitle: Visitor example
    N1["Credit"]
    N2["Accept visitor"]
    N3["Credit contribution"]
    N4["Refund"]
    N5["Refund contribution"]
    N6["Net audit"]
    N1 --> N2
    N2 --> N3
    N4 --> N2
    N2 --> N5
    N3 --> N6
    N5 --> N6
```

## In this project

The Net visitor combines the credits and refund for a net of 14,000 cents.

**Counterexample.** Summing only the credit records reports 16,000 cents and omits the refund.

[Financial_audit_accounts_for_every_movement_type](ClosingTests.cs) · [Closing.cs](Closing.cs)

## Tradeoffs

- **Benefit.** New operations can be added when the element types are stable, and the visitor interface records which types the operation covers.
- **Cost.** Adding an element type requires existing visitors to handle it. Some visitors need access to data the element would otherwise keep private.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/visitor/) · [Acyclic Visitor](../122-acyclic-visitor/README.md) · [Double Dispatch](../128-double-dispatch/README.md)
