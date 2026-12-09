# Thread-Specific Storage

## Pattern

Thread-Specific Storage gives each physical thread its own value. Logical execution context can carry operation metadata across thread changes when the runtime or application propagates it.

[Pattern-Oriented Software Architecture on concurrency](https://www.dre.vanderbilt.edu/~schmidt/POSA/POSA2/conc-patterns.html)

## Use case

Use thread-local state for a scratch resource tied to one worker. Use operation context for a payment correlation key that must travel with a call.

## How it works

```mermaid
flowchart LR
    accTitle: Thread-Specific Storage example
    N1["Originating thread"]
    N2["Thread-local scratch state"]
    N3["Capture logical context"]
    N4["Destination thread sees payment P1"]
    N5["Destination thread"]
    N6["Own thread-local storage"]
    N1 --> N2
    N1 --> N3
    N3 --> N4
    N5 --> N6
```

## In this project

The test sets a ThreadLocal and an AsyncLocal value, then runs the captured ExecutionContext on another thread. The destination sees logical payment P1 and no source thread-local value.

**Counterexample.** Storing a correlation ID only on the physical thread loses it after the operation moves to another thread.

[Logical_context_can_be_carried_to_another_thread](ConcurrencyTests.cs)

## Tradeoffs

- **Benefit.** Per-thread resources avoid sharing mutable scratch state across workers. Logical context preserves metadata shared by one operation.
- **Cost.** Thread locals can retain resources for the life of pooled threads. Logical context should use explicit lifetimes to avoid accidental context bleed.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/thread-specific-storage/) · [Context Object](../048-context-object/README.md) · [Dependency Injection](../152-dependency-injection/README.md)
