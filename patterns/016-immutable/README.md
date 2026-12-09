# Immutable

## Pattern

An immutable value keeps its state after construction. Changes produce a new value, allowing earlier readers to continue using the snapshot they originally observed.

## Use case

Use it for transfer snapshots shared across audit, display, and reconciliation code.

## How it works

```mermaid
flowchart LR
    accTitle: Immutable example
    N1["Snapshot of 8000 cents"]
    N2["Reader A"]
    N3["Copy with new amount"]
    N4["Snapshot of 300 cents"]
    N5["Reader B"]
    N1 --> N2
    N1 --> N3
    N3 --> N4
    N4 --> N5
```

## In this project

Updating the amount with a record copy produces 300 cents in the new transfer. The original still holds 8,000 cents.

**Counterexample.** Changing a shared MutableAmount instance to 300 cents also changes what an earlier reader sees through its reference.

[ImmutableSnapshotKeepsPriorAmount](InitiationTests.cs) · [Initiation.cs](Initiation.cs)

## Tradeoffs

- **Benefit.** Readers can retain a stable value without synchronizing later updates to that value.
- **Cost.** Copies cost memory and can be shallow. Nested mutable collections need their own ownership policy.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/immutable/) · [Prototype](../021-prototype/README.md) · [Value Object](../025-value-object/README.md)
