# Flyweight

## Pattern

Flyweight shares immutable data common to many objects. Per-object data stays outside the shared value and is supplied by the caller or stored on each entry.

[Robert Nystrom’s Game Programming Patterns](https://github.com/munificent/game-programming-patterns)

## Use case

Use it when statement entries share institution metadata and independently keep their own amounts.

## How it works

```mermaid
flowchart TD
    accTitle: Flyweight example
    N1["Institution key"]
    N2["Flyweight pool"]
    N3["Shared institution"]
    N4["Debit amount"]
    N5["Debit entry"]
    N6["Refund amount"]
    N7["Refund entry"]
    N1 --> N2
    N2 --> N3
    N4 --> N5
    N6 --> N7
    N3 --> N5
    N3 --> N7
```

## In this project

The 8,000-cent debit and the 2,000-cent refund reference the same institution object while retaining different amounts.

**Counterexample.** Pooling the entire entry by institution key would return the debit's amount for the refund.

[Amount_is_extrinsic_while_immutable_institution_is_shared](ClosingTests.cs) · [Closing.cs](Closing.cs)

## Tradeoffs

- **Benefit.** Repeated immutable metadata can be stored once and reused across many entries.
- **Cost.** The shared key must represent every intrinsic field. Pool lifetime and contention can outweigh memory savings for small datasets.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/flyweight/) · [Immutable](../016-immutable/README.md) · [Object Pool](../106-object-pool/README.md)
