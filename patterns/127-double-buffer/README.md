# Double Buffer

## Pattern

Double Buffer holds a complete visible snapshot while the next snapshot is prepared separately. Publication switches readers to the new buffer at one boundary.

[Robert Nystrom’s Game Programming Patterns](https://github.com/munificent/game-programming-patterns)

## Use case

Use it for a dashboard whose count and amount must come from the same reporting snapshot.

## How it works

```mermaid
flowchart LR
    accTitle: Double Buffer example
    N1["Published snapshot A"]
    N2["Readers"]
    N3["Writer"]
    N4["Build snapshot B separately"]
    N5["Swap published reference"]
    N6["Readers see complete snapshot B"]
    N1 --> N2
    N3 --> N4
    N4 --> N5
    N5 --> N6
```

## In this project

A controlled read during construction sees the old count of 1 and total of 8,000 cents. After publication it sees count 2 and 16,000 cents.

**Counterexample.** Updating fields individually exposes an intermediate pair with count 2 and the old 8,000-cent total.

[Concurrent_reader_sees_previous_snapshot_while_next_is_built](ClosingTests.cs) · [Closing.cs](Closing.cs)

## Tradeoffs

- **Benefit.** Readers can keep using a complete snapshot while a writer prepares the next version.
- **Cost.** Two snapshots use extra storage. Safe publication and ownership rules are needed if an old buffer is reused while readers still hold it.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/double-buffer/) · [Immutable](../016-immutable/README.md) · [Dirty Flag](../126-dirty-flag/README.md)
