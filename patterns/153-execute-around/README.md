# Execute Around

## Pattern

Execute Around wraps an operation with lifecycle steps that are the same for every caller. The wrapper owns acquisition and cleanup while the caller supplies the varying work.

## Use case

Use it when receipt parsing needs a reader that must be released even when malformed input throws.

## How it works

```mermaid
flowchart LR
    accTitle: Execute Around example
    N1["Acquire resource"]
    N2["Execute parse callback"]
    N3["Cleanup on success"]
    N4["Cleanup and propagate error"]
    N1 --> N2
    N2 --> N3
    N2 -->|exception| N4
```

## In this project

ResourceScope releases the resource after the parsing callback throws a FormatException.

**Counterexample.** A cleanup call written after parsing is skipped when parsing throws before reaching that call.

[Scope_releases_reader_on_parse_error](CompositionTests.cs) · [Composition.cs](Composition.cs)

## Tradeoffs

- **Benefit.** The lifecycle policy can be reused once and tested on exceptional paths.
- **Cost.** The wrapper must define whether callbacks may escape or retain the resource. Different ownership requirements can need different scopes.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/execute-around/) · [Template Method](../043-template-method/README.md) · [Resource Acquisition Is Initialization (RAII)](../163-resource-acquisition-is-initialization/README.md)
