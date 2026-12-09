# Function Composition

## Pattern

Function Composition connects functions by passing one function's output to the next function's input. The result is a new function that represents the complete transformation.

## Use case

Use it for an import path that normalizes text, parses cents, and constructs a request using the same pipeline for every row.

## How it works

```mermaid
flowchart LR
    accTitle: Function Composition example
    N1["Raw text"]
    N2["Trim"]
    N3["Parse integer cents"]
    N4["Construct payment request"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
```

## In this project

The pipeline trims and parses 8000 as 8,000 cents and rejects blank input as invalid numeric text.

**Counterexample.** Inserting an unneeded division into the chain changes 8,000 cents into 80 and gives the following step a different unit.

[FunctionCompositionDoesNotChangeTheMonetaryUnit](PolicyTests.cs) · [Policies.cs](Policies.cs)

## Tradeoffs

- **Benefit.** Small, typed transformations can be reused and tested as individual functions.
- **Cost.** The input and output contracts must cover units and failures as well as types. Deep chains can hide where an exception originated.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/function-composition/) · [Combinator](../029-combinator/README.md) · [Pipeline](../133-pipeline/README.md)
