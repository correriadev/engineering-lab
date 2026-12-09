# Game Loop

## Pattern

A game loop repeatedly advances a simulation and publishes observations. A controlled simulation clock can make updates reproducible across runs.

[Robert Nystrom’s Game Programming Patterns](https://github.com/munificent/game-programming-patterns)

## Use case

Use it in a payment simulator where a transfer should settle after a fixed number of virtual ticks.

## How it works

```mermaid
flowchart LR
    accTitle: Game Loop example
    N1["Virtual clock"]
    N2["Advance one tick"]
    N3["Update settlement"]
    N4{"Due?"}
    N5["Mark simulated payment settled"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N4 -->|no| N2
    N4 -->|yes| N5
```

## In this project

The fixture reaches settlement after three virtual ticks without waiting for wall-clock time to pass.

**Counterexample.** A wall-clock-based fixture reports different completion depending on how far the external clock has moved when the test checks it.

[Three_virtual_ticks_do_not_depend_on_wall_time](ClosingTests.cs) · [Closing.cs](Closing.cs)

## Tradeoffs

- **Benefit.** A deterministic loop makes state progression and replay straightforward to test.
- **Cost.** Fixed ticks need a policy for slow updates and catch-up. Production settlement still needs a real scheduling and persistence model.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/game-loop/) · [Update Method](../135-update-method/README.md) · [Dependency Injection](../152-dependency-injection/README.md)
