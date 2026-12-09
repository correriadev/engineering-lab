# Twin

## Pattern

Twin combines responsibilities in cooperating objects, often where each object must fit a different base class or interface. The paired roles need a clear way to coordinate shared state.

## Use case

Use it when a receipt reader and exporter have separate responsibilities while both need the same current receipt status.

## How it works

```mermaid
flowchart LR
    accTitle: Twin example
    N1["Receipt view"]
    N2["Shared ReceiptReader"]
    N3["Current receipt status"]
    N4["Receipt exporter"]
    N1 --> N2
    N2 --> N3
    N4 --> N2
```

## In this project

The local example wires an exporter to the shared ReceiptReader. After the state changes to settled, the exporter returns the updated status.

**Counterexample.** An exporter with a disconnected reader continues returning accepted for that receipt.

[Reader_and_exporter_share_one_source_of_receipt_status](CompositionTests.cs) · [Composition.cs](Composition.cs)

## Tradeoffs

- **Benefit.** The paired roles can retain their own contracts while coordinating access to the same state.
- **Cost.** Closely linked objects need deliberate lifetime and update rules. The exercise illustrates shared state through one-way delegation.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/twin/) · [Role Object](../022-role-object/README.md) · [Delegation](../151-delegation/README.md)
