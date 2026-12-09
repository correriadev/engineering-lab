# Monostate

## Pattern

Monostate gives all instances of a type the same underlying state, usually through static fields, while exposing an ordinary instance interface.

## Use case

Use it only for configuration or a policy value that genuinely has one process-wide scope.

## How it works

```mermaid
flowchart LR
    accTitle: Monostate example
    N1["First SharedOptions instance"]
    N2["Static address"]
    N3["Second SharedOptions instance"]
    N4["Write address B"]
    N5["Both instances read B"]
    N1 --> N2
    N3 --> N2
    N4 --> N2
    N2 --> N5
```

## In this project

Two regular ParticipantOptions objects retain independent addresses. Two SharedOptions objects expose the same address after the second instance assigns B.

**Counterexample.** Using Monostate for per-participant options makes the second write overwrite the value observed through the first instance.

[Two_objects_with_static_fields_leak_configuration](CompositionTests.cs) · [Composition.cs](Composition.cs)

## Tradeoffs

- **Benefit.** Callers can use ordinary object construction while sharing one configured value.
- **Cost.** Shared mutable state can couple unrelated clients and tests. Initialization order and concurrent updates need an explicit policy.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/monostate/) · [Multiton](../159-multiton/README.md) · [Singleton](../167-singleton/README.md)
