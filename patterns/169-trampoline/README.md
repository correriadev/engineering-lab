# Trampoline

## Pattern

A trampoline replaces deep recursive calls with values describing the next step. A loop executes those steps until it receives a final result.

## Use case

Use it to follow a long chain of payment references without growing one stack frame per hop.

## How it works

```mermaid
flowchart TD
    accTitle: Trampoline example
    N1["Start at reference"]
    N2["Visit next node"]
    N3{"Already visited?"}
    N4["Report cycle"]
    N5{"More references?"}
    N6["Return next step"]
    N7["Return final count"]
    N1 --> N2
    N2 --> N3
    N3 -->|yes| N4
    N3 -->|no| N5
    N5 -->|yes| N6
    N6 --> N2
    N5 -->|no| N7
```

## In this project

The traversal reports 20,001 visited nodes for the linear chain and raises an error after the test adds a cycle.

**Counterexample.** A bounded recursive stand-in stops before traversing the chain and illustrates how a direct recursive path depends on a call-depth budget.

[Long_reference_chain_finishes_with_constant_call_stack_and_detects_cycle](CompositionTests.cs) · [Composition.cs](Composition.cs)

## Tradeoffs

- **Benefit.** The loop keeps call stack depth independent of the chain length.
- **Cost.** Representing each step as a value can allocate more objects. Cycle detection and other traversal state still use memory.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/trampoline/) · [Iterator](../131-iterator/README.md) · [Update Method](../135-update-method/README.md)
