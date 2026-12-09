# Dirty Flag

## Pattern

A dirty flag marks a computed value as stale when its inputs change. The next read recomputes the value and clears the flag.

[Robert Nystrom’s Game Programming Patterns](https://github.com/munificent/game-programming-patterns)

## Use case

Use it for a statement total read frequently between comparatively infrequent payment and refund updates.

## How it works

```mermaid
flowchart LR
    accTitle: Dirty Flag example
    N1["Apply movement"]
    N2["Mark cached total dirty"]
    N3["Read total"]
    N4{"Dirty?"}
    N5["Recompute and clear flag"]
    N6["Return cached total"]
    N1 --> N2
    N3 --> N4
    N4 -->|yes| N5
    N4 -->|no| N6
```

## In this project

Reading a statement after a credit gives 8,000 cents. Applying a refund makes the next read recompute the total as 6,000 cents.

**Counterexample.** A cached total without invalidation keeps showing 8,000 cents after the refund.

[Refund_invalidates_a_previously_materialized_total](ClosingTests.cs) · [Closing.cs](Closing.cs)

## Tradeoffs

- **Benefit.** Multiple changes can be absorbed before one recomputation, and unchanged values can be read cheaply.
- **Cost.** Every relevant mutation must mark the result dirty. Concurrent updates need coordination so a recompute cannot clear a newer invalidation.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/dirty-flag/) · [Double Buffer](../127-double-buffer/README.md) · [Caching](../138-caching/README.md)
