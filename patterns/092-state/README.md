# State

## Pattern

State makes an object's permitted behavior depend on its current state. The object can delegate state-specific behavior to state objects. This exercise expresses the transition rules directly with an enum and terminal outcomes.

## Use case

Use it for settlements whose status may arrive out of order and must never regress after settlement or rejection.

## How it works

```mermaid
stateDiagram-v2
    [*] --> Accepted
    Accepted --> Pending
    Pending --> Settled
    Pending --> Rejected
    Accepted --> Settled
    Accepted --> Rejected
    Settled --> Settled: Ignore late update
    Rejected --> Rejected: Ignore late update
```

## In this project

After Accepted moves through Pending to Settled, a later Pending event leaves the payment Settled.

**Counterexample.** Assigning the most recently arrived status unconditionally would change a completed payment back to Pending.

[StateRejectsLateTransitionFromTerminalOutcome](SettlementTests.cs) · [Settlement.cs](Settlement.cs)

## Tradeoffs

- **Benefit.** Explicit transition rules make legal changes visible and allow late and duplicate messages to be handled intentionally.
- **Cost.** Larger state models need tests for every relevant transition, including events that arrive late or repeat.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/state/) · [Version Number](../072-version-number/README.md) · [Saga](../091-saga/README.md)
