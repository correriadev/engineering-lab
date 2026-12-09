# Abstract Factory

## Pattern

Abstract Factory supplies a family of related products behind one creation interface. A client gets products from the same family so their assumptions about inputs and outputs agree.

## Use case

Use it for payment routes where a key and an account number require different validators and encoders.

## How it works

```mermaid
flowchart LR
    accTitle: Abstract Factory example
    N1["Initiation"]
    N2["Selected route family"]
    N3["Validator"]
    N4["Encoder"]
    N5["Route-specific payload"]
    N1 --> N2
    N2 --> N3
    N2 --> N4
    N3 -->|accepts input| N4
    N4 --> N5
```

## In this project

KeyRoute provides both parts for a key and produces the key payload. AccountRoute rejects that input when used as a complete family.

**Counterexample.** Pairing the key validator with the account encoder accepts the key and produces an account payload for the wrong route.

[AbstractFactoryKeepsValidatorAndEncoderCompatible](InitiationTests.cs) · [Initiation.cs](Initiation.cs)

## Tradeoffs

- **Benefit.** Clients that consume the common factory contract can accept another product family through the same creation operations.
- **Cost.** Expanding the family with a new product requires updating every factory. Rarely used combinations can add unnecessary indirection.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/abstract-factory/) · [Factory Kit](../013-factory-kit/README.md) · [Factory Method](../014-factory-method/README.md)
