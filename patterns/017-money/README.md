# Money

## Pattern

Money models an amount with explicit units and arithmetic rules. This exercise represents BRL in whole cents and converts to decimal reais at the boundary.

## Use case

Use it for reservation, settlement, and statement calculations where even a one-cent discrepancy matters.

## How it works

```mermaid
flowchart LR
    accTitle: Money example
    N1["Decimal BRL"]
    N2["Validate whole cents"]
    N3["Money in cents"]
    N4["Exact cent arithmetic"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
```

## In this project

The test accumulates one-cent amounts to exactly R$0.10 and rejects R$0.001 because it cannot be represented in whole cents.

**Counterexample.** Adding the same amounts as binary floating-point values produces a different numeric result from 0.10.

[MoneyAccumulatesExactCents](InitiationTests.cs) · [Initiation.cs](Initiation.cs)

## Tradeoffs

- **Benefit.** Centralizing scale and precision gives all callers the same representation rules.
- **Cost.** Multi-currency arithmetic needs currency identity, rounding, and conversion policies. Integer storage also has a finite range.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/money/) · [Converter](../009-converter/README.md) · [Value Object](../025-value-object/README.md)
