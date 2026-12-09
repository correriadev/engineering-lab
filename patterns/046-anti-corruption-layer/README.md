# Anti-Corruption Layer

## Pattern

An Anti-Corruption Layer translates between a foreign model and the application's domain model. It covers differences in meaning, units, and identity across a system boundary.

## Use case

Use it to integrate payment providers that represent equivalent settlements with different status codes and amount scales.

## How it works

```mermaid
flowchart LR
    accTitle: Anti-Corruption Layer example
    N1["Provider A cents and status"]
    N2["Provider A translation"]
    N3["Canonical settlement"]
    N4["Provider B reais and status"]
    N5["Provider B translation"]
    N1 --> N2
    N2 --> N3
    N4 --> N5
    N5 --> N3
```

## In this project

The adapters turn provider A's 8,000 cents and provider B's R$80.00 into equal settlement results with the same identity.

**Counterexample.** Feeding provider B's status string to provider A's translator yields a different outcome for the equivalent settlement.

[AntiCorruptionLayerNormalizesBothProviders](ParticipantTests.cs) · [Initiation.cs](Initiation.cs) · [ParticipantContracts.cs](ParticipantContracts.cs)

## Tradeoffs

- **Benefit.** The local model can evolve in domain terms while each provider's mapping absorbs changes at the boundary.
- **Cost.** Bidirectional or lossy mappings are costly to maintain. Boundaries need contract tests for unfamiliar values and compatibility changes.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/anti-corruption-layer/) · [Adapter](../045-adapter/README.md) · [Gateway](../051-gateway/README.md)
