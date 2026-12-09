# Data Transfer Object (DTO)

## Pattern

A Data Transfer Object defines the data that crosses an operation or process boundary. A projection makes the serialized fields part of an explicit contract.

## Use case

Use it for a payment response that exposes the identifier and amount while keeping reservation internals private.

## How it works

```mermaid
flowchart LR
    accTitle: Data Transfer Object (DTO) example
    N1["Stored payment"]
    N2["PaymentView projection"]
    N3["Id and Cents"]
    N4["JSON response"]
    N5["Internal reservation key"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N1 --> N5
```

## In this project

PaymentView projects a stored row into JSON with exactly Cents and Id.

**Counterexample.** Serializing the persistence record directly also includes the private reservation key.

[DtoExcludesInternalReservationKey](ParticipantTests.cs) · [ParticipantContracts.cs](ParticipantContracts.cs)

## Tradeoffs

- **Benefit.** The public shape evolves independently of storage and can be reviewed or tested field by field.
- **Cost.** Projection adds mapping code and can drift from the contract without versioning and compatibility checks.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/data-transfer-object/) · [Data Mapper](../060-data-mapper/README.md) · [Partial Response](../187-partial-response/README.md)
