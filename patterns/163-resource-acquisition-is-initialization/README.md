# Resource Acquisition Is Initialization (RAII)

## Pattern

Resource Acquisition Is Initialization ties resource ownership to a scope so cleanup follows the owner's lifetime. In C#, using or await using gives a deterministic disposal boundary for an acquired resource.

## Use case

Use it for a stream or lease that must be released when cancellation interrupts a payment export.

## How it works

```mermaid
flowchart LR
    accTitle: Resource Acquisition Is Initialization (RAII) example
    N1["Acquire resource"]
    N2["Enter await using scope"]
    N3["Run operation"]
    N4["Dispose resource"]
    N1 --> N2
    N2 --> N3
    N3 -->|success or cancellation| N4
```

## In this project

The exercise cancels an operation inside an async disposal scope and verifies that the instrumented resource is released.

**Counterexample.** A manual cleanup placed after an operation that throws cancellation is never reached, leaving the resource unreleased.

[Cancellation_disposes_the_owned_stream](CompositionTests.cs) · [Composition.cs](Composition.cs)

## Tradeoffs

- **Benefit.** Normal completion, exceptions, and cancellation follow the same cleanup path.
- **Cost.** Resource ownership needs an unambiguous scope. Async disposal itself can fail, and shared ownership requires a different lifetime contract.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/resource-acquisition-is-initialization/) · [Object Pool](../106-object-pool/README.md) · [Execute Around](../153-execute-around/README.md)
