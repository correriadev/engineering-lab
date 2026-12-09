# Delegation

## Pattern

Delegation forwards a responsibility from one object to another through an explicit operation. Multiple callers can share the same behavior without inheriting it.

## Use case

Use it when HTTP and worker channels receive instant payment keys that must normalize to the same identity.

## How it works

```mermaid
flowchart LR
    accTitle: Delegation example
    N1["HTTP channel"]
    N2["InstantPaymentKey normalization"]
    N3["Canonical key"]
    N4["Worker channel"]
    N1 --> N2
    N2 --> N3
    N4 --> N2
```

## In this project

Different spellings passed through `InstantPaymentKey` produce a single distinct value.

**Counterexample.** Separate normalization functions in different adapters return different identifiers for the same input.

[Channels_delegate_key_normalization_to_one_type](CompositionTests.cs) · [Composition.cs](Composition.cs)

## Tradeoffs

- **Benefit.** One normalization rule can change while all delegating callers keep the same contract.
- **Cost.** Extra forwarding adds little value when ownership is unclear. Avoid chains that obscure which component actually performs the behavior.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/delegation/) · [Adapter](../045-adapter/README.md) · [Servant](../164-servant/README.md)
