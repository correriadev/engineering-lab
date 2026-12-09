# Step Builder

## Pattern

A step builder exposes a different interface after each construction step. The visible methods encode which required steps still need to happen.

## Use case

Use it for payment construction where payer, destination, and amount must appear in a prescribed order.

## How it works

```mermaid
flowchart TD
    accTitle: Step Builder example
    N1["Start"]
    N2["From payer"]
    N3["Destination step"]
    N4["To recipient"]
    N5["Amount step"]
    N6["Pay amount"]
    N7["Transfer"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N4 --> N5
    N5 --> N6
    N6 --> N7
```

## In this project

The valid chain compiles and builds the expected transfer. The example compiles a caller that skips To and checks that Pay is unavailable there.

**Counterexample.** An unrestricted draft can build an object with a null destination even though the amount was supplied.

**Scope.** The test compiles both call chains using Roslyn and checks diagnostic CS1061 for the incomplete chain.

[StepBuilderOnlyExposesTheNextStage](InitiationTests.cs) · [ConsumerCompiler.cs](ConsumerCompiler.cs) · [Initiation.cs](Initiation.cs)

## Tradeoffs

- **Benefit.** The compiler detects missing or out-of-order steps in ordinary typed calls.
- **Cost.** Many optional paths can lead to many interfaces and a rigid workflow. Values still need domain validation at the appropriate step.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project. The test uses Roslyn to compile its caller snippets.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/step-builder/) · [Builder](../001-builder/README.md) · [Fluent Interface](../015-fluent-interface/README.md)
