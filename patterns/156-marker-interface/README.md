# Marker Interface

## Pattern

A marker interface labels objects as members of a category using a type contract with no required methods. Code can select or route marked objects while applying separate behavior to them.

## Use case

Use it to recognize settlement messages that must go through an idempotent processing path.

## How it works

```mermaid
flowchart LR
    accTitle: Marker Interface example
    N1["Incoming confirmation"]
    N2["Recognize marker"]
    N3["Check event identity"]
    N4["Apply effect"]
    N5["Skip effect"]
    N1 --> N2
    N2 --> N3
    N3 -->|new| N4
    N3 -->|repeated| N5
```

## In this project

The consumer sees the marked confirmation twice but applies one effect after checking its event identity.

**Counterexample.** A handler that only checks the marker accepts both deliveries and applies the effect twice.

[New_marked_message_still_requires_effect_deduplication](CompositionTests.cs) · [Composition.cs](Composition.cs)

## Tradeoffs

- **Benefit.** A type-level label can make an admission or routing rule explicit in ordinary method signatures.
- **Cost.** A marker carries no runtime guarantee by itself. The selected handler still needs to enforce every claimed invariant.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/marker-interface/) · [Separated Interface](../053-separated-interface/README.md) · [Microservices Idempotent Consumer](../085-microservices-idempotent-consumer/README.md)
