# Update Method

## Pattern

Update Method delegates simulation updates to each entity. At a tick, the scheduler supplies elapsed time and each entity applies its own rules.

[Robert Nystrom’s Game Programming Patterns](https://github.com/munificent/game-programming-patterns)

## Use case

Use it to model payments with different settlement deadlines in the same simulations.

## How it works

```mermaid
flowchart LR
    accTitle: Update Method example
    N1["Simulation tick with elapsed time"]
    N2["Update each payment"]
    N3["Evaluate entity deadline"]
    N4["Due payments"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
```

## In this project

Payment 2 becomes due after one unit of elapsed time whether the list is in its original order or reversed.

**Counterexample.** Using the item's index to decide what becomes due selects payment 1 or payment 2 depending on list order.

[Reordering_entities_preserves_due_payments](ClosingTests.cs) · [Closing.cs](Closing.cs)

## Tradeoffs

- **Benefit.** Each entity owns its elapsed-time logic while the coordinator can update a whole collection uniformly.
- **Cost.** Entities that interact within the same tick can introduce order dependence. Define whether they read a shared snapshot or observe earlier updates.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/update-method/) · [Game Loop](../130-game-loop/README.md) · [Object Mother](../161-object-mother/README.md)
