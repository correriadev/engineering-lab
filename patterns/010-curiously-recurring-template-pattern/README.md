# Curiously Recurring Template Pattern (CRTP)

## Pattern

The Curiously Recurring Template Pattern passes the derived type to a generic base type. The base can return that concrete type so fluent chaining retains derived operations.

## Use case

Use it for fixture builders that share an amount step and offer different follow-up steps for key and account routing.

## How it works

```mermaid
flowchart LR
    accTitle: Curiously Recurring Template Pattern (CRTP) example
    N1["KeyFixture"]
    N2["FixtureBuilder of KeyFixture"]
    N3["Amount returns KeyFixture"]
    N4["Set key"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
```

## In this project

After setting the amount to 123 cents, the key fixture can still set the key. The test checks both configured values.

**Counterexample.** A base builder that returns an untyped object forces callers to cast. The example tries an incompatible fixture cast and fails at runtime.

[CrtpPreservesSpecificBuilderType](InitiationTests.cs) · [Initiation.cs](Initiation.cs)

## Tradeoffs

- **Benefit.** Shared fluent operations keep their code in one place and preserve the derived type at compile time.
- **Cost.** Self-referential generics complicate signatures and inheritance. A small builder with few shared operations can be simpler to implement directly.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/curiously-recurring-template-pattern/) · [Fluent Interface](../015-fluent-interface/README.md) · [Step Builder](../023-step-builder/README.md)
