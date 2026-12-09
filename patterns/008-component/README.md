# Component

## Pattern

Component splits a larger object into parts that own separate responsibilities. A coordinator composes those parts and directs interactions through their interfaces.

## Use case

Use it for a payment simulator whose clock, transport, and journal need independent substitutes for tests.

## How it works

```mermaid
flowchart LR
    accTitle: Component example
    N1["PaymentSimulator"]
    N2["Clock"]
    N3["Send callback"]
    N4["Record callback"]
    N1 --> N2
    N1 --> N3
    N1 --> N4
```

## In this project

The simulator reads a controlled clock without sending a payment. Later operations record the expected instant and send two transfers.

**Counterexample.** A simulator that advances its clock as part of sending couples time progression to transport effects.

[ComponentCanAdvanceClockWithoutSending](InitiationTests.cs) · [Initiation.cs](Initiation.cs)

## Tradeoffs

- **Benefit.** Replace one capability without reimplementing the simulator or pulling in its other dependencies.
- **Cost.** Coordination still needs an owner. Dependencies or operation order can become hard to trace when they live only in wiring.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/component/) · [Delegation](../151-delegation/README.md) · [Dependency Injection](../152-dependency-injection/README.md)
