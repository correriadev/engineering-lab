# Singleton

## Pattern

A Singleton gives a type one shared instance within a defined lifetime. It is suitable for a stable, immutable reference value whose callers can all use the same instance.

## Use case

Use it for an immutable codebook that maps every local status code the same way.

## How it works

```mermaid
flowchart LR
    accTitle: Singleton example
    N1["Callers"]
    N2["Singleton StatusCatalog"]
    N3["Decode code"]
    N4["Restarted host"]
    N5["New in-memory deduplication set"]
    N1 --> N2
    N2 --> N3
    N4 --> N5
```

## In this project

Two lookups obtain the same StatusCatalog instance. A separate in-memory deduplication set remembers a payment within one host and accepts it again in a new host.

**Counterexample.** Using process-local state to deduplicate across restarts forgets the earlier payment when the process state disappears.

[Shared_codebook_is_immutable_but_process_dedup_disappears_on_restart](CompositionTests.cs) · [Composition.cs](Composition.cs)

## Tradeoffs

- **Benefit.** A reusable immutable lookup avoids repeated initialization and makes consistent decoding easy.
- **Cost.** Singleton lifetime is limited to its scope, and mutable global state can couple unrelated work. Durable guarantees require durable state.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/singleton/) · [Monostate](../158-monostate/README.md) · [Multiton](../159-multiton/README.md)
