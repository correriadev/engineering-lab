# Converter

## Pattern

A converter translates between representations with a defined mapping. When both forms preserve the required information, converting there and back should restore the original value.

## Use case

Use it at a money boundary where an interface reports BRL and internal calculations use integer cents.

## How it works

```mermaid
flowchart LR
    accTitle: Converter example
    N1["Integer cents"]
    N2["Convert to decimal BRL"]
    N3["Decimal reais"]
    N4["Convert to cents"]
    N5["Original cent amount"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N4 --> N5
```

## In this project

The exercise round-trips 1 and 8,099 cents through a decimal value in reais. Both cases return the original cent amount.

**Counterexample.** Dividing again after a representation already changed to reais applies the scale twice and loses value.

[ConverterPreservesCents](InitiationTests.cs) · [Initiation.cs](Initiation.cs)

## Tradeoffs

- **Benefit.** One explicit conversion defines units and validation for every caller that crosses the boundary.
- **Cost.** Lossy representations need an explicit rounding or rejection policy. A two-way converter also needs tests for range and precision.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/converter/) · [Money](../017-money/README.md) · [Data Mapper](../060-data-mapper/README.md)
