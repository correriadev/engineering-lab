# Acyclic Visitor

## Pattern

Acyclic Visitor gives each visitable type an optional visitor interface. A visitor implements the interfaces for the types it handles, and a visit can report that an operation is unsupported.

## Use case

Use it for a refund-specific audit that needs to inspect refunds even though the same statement also contains credits.

## How it works

```mermaid
flowchart LR
    accTitle: Acyclic Visitor example
    N1["Movement"]
    N2["Try visitor capability"]
    N3["Record refund ID"]
    N4["Skip credit"]
    N1 --> N2
    N2 -->|refund supported| N3
    N2 -->|credit unsupported| N4
```

## In this project

RefundAudit handles the refund with ID 3 and declines a credit. It can implement the refund interface on its own.

**Counterexample.** One visitor interface that requires every movement type forces a refund-only audit to supply credit handling too.

[Refund_audit_only_accepts_its_optional_movement_interface](ClosingTests.cs) · [Closing.cs](Closing.cs)

## Tradeoffs

- **Benefit.** New visitors can adopt the subset of operations they need without changing every visitor implementation.
- **Cost.** Each visit must check capability, and callers need a policy for unsupported visits. Selective coverage can accidentally omit a required audit.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/acyclic-visitor/) · [Double Dispatch](../128-double-dispatch/README.md) · [Visitor](../136-visitor/README.md)
