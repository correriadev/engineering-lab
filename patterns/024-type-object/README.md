# Type Object

## Pattern

Type Object represents a category as a data object that instances can select and share. The category carries configuration or behavior that would otherwise live in a subclass or a cluster of flags.

[Robert Nystrom’s Game Programming Patterns](https://github.com/munificent/game-programming-patterns)

## Use case

Use it when initiation channels have configurable limits and operations can add a channel without introducing new payment types.

## How it works

```mermaid
flowchart TD
    accTitle: Type Object example
    N1["Channel identifier"]
    N2["ChannelCatalog"]
    N3["Channel type object"]
    N4["Limit check"]
    N5["Accept or reject payment"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N4 --> N5
```

## In this project

ChannelCatalog configures app and kiosk limits of 9,000 and 2,000 cents. The same 8,000-cent payment passes the app limit and fails the kiosk limit.

**Counterexample.** Boolean flags can select both channels at once. An ambiguous limit obscures the intended channel.

[TypeObjectAddsChannelWithItsOwnLimit](InitiationTests.cs) · [Initiation.cs](Initiation.cs)

## Tradeoffs

- **Benefit.** New categories can often be configured and selected through one operation.
- **Cost.** Invalid or missing type definitions become runtime concerns. Historical decisions may require a version of the category configuration.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/type-object/) · [Factory](../012-factory/README.md) · [Strategy](../042-strategy/README.md)
