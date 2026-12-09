# Double-Checked Locking

## Pattern

Double-Checked Locking first checks whether an object is already available. It takes a lock only for initialization, checks again inside the lock, and safely publishes the initialized value.

## Use case

Use it for a lookup table that is expensive to build once and read frequently by concurrent workers.

## How it works

```mermaid
flowchart LR
    accTitle: Double-Checked Locking example
    N1["Read codebook"]
    N2{"Already published?"}
    N3["Use initialized table"]
    N4["Take lock and recheck"]
    N5["Initialize once"]
    N6["Safely publish table"]
    N1 --> N2
    N2 -->|yes| N3
    N2 -->|no| N4
    N4 --> N5
    N5 --> N6
```

## In this project

Parallel readers load the codebook, observe the initialized value, and invoke the factory once.

**Counterexample.** Publishing a mutable dictionary before populating it gives readers an interval in which it is visible but incomplete.

[Factory_is_called_once_and_readers_get_initialized_codes](ConcurrencyTests.cs) · [Concurrency.cs](Concurrency.cs)

## Tradeoffs

- **Benefit.** Reads after publication can avoid initialization lock contention. The reference uses the runtime's volatile read and write operations to publish the table safely.
- **Cost.** Correct memory visibility is subtle. A standard lazy-initialization primitive is easier to reason about when it meets the lifetime and error requirements.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/double-checked-locking/) · [Lockable Object](../103-lockable-object/README.md) · [Singleton](../167-singleton/README.md)
