# Mute Idiom

## Pattern

The Mute Idiom keeps a specifically classified noncritical exception from interrupting the primary operation. The muted path can still report failure through a result or diagnostic.

## Use case

Use it for a best-effort receipt notice after a financial operation whose outcome is already known.

## How it works

```mermaid
flowchart LR
    accTitle: Mute Idiom example
    N1["Operation throws"]
    N2{"Optional effect?"}
    N3["Report delivery failure"]
    N4["Propagate required-operation failure"]
    N1 --> N2
    N2 -->|yes| N3
    N2 -->|no| N4
```

## In this project

OptionalNotice reports false when delivery throws an IOException. The same exception propagates when raised on a required path.

**Counterexample.** Catching the financial failure and returning success hides an unsuccessful operation from the caller.

[Optional_delivery_failure_is_observable_and_financial_failure_propagates](CompositionTests.cs) · [Composition.cs](Composition.cs)

## Tradeoffs

- **Benefit.** Optional effects can fail without masking the primary operation's result.
- **Cost.** Overly broad suppression hides defects. Classify exceptions at the boundary and keep enough diagnostic or result information to investigate them.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/mute-idiom/) · [Fallback](../114-fallback/README.md) · [Execute Around](../153-execute-around/README.md)
