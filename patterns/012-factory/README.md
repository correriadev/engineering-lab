# Factory

## Pattern

A factory chooses and creates an implementation for a caller using a stable input contract. The selection and construction decision stays in one place.

## Use case

Use it to select a key or account route from a payment initiation mode encoded in a request.

## How it works

```mermaid
flowchart LR
    accTitle: Factory example
    N1["Requested mode"]
    N2["Routes.Create"]
    N3{"Mode recognized?"}
    N4["Concrete route"]
    N5["Submit"]
    N6["Argument error"]
    N1 --> N2
    N2 --> N3
    N3 -->|yes| N4
    N4 --> N5
    N3 -->|no| N6
```

## In this project

Routes.Create resolves the account mode and the submit path produces the account payload for 123. The factory rejects an invented mode.

**Counterexample.** Defaulting an unrecognized mode to the account route silently accepts a request with an invalid discriminator.

[FactoryRefusesUnrecognizedMode](InitiationTests.cs) · [Initiation.cs](Initiation.cs)

## Tradeoffs

- **Benefit.** Callers depend on the product interface and reuse the same construction rules.
- **Cost.** The selection logic must evolve as variants are added. Callers still need to handle unsupported modes explicitly.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/factory/) · [Abstract Factory](../006-abstract-factory/README.md) · [Factory Method](../014-factory-method/README.md)
