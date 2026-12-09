# Gateway

## Pattern

A gateway wraps access to an external system in an operation shaped for the application. It owns protocol handling, including how to resolve ambiguous outcomes.

[Martin Fowler’s enterprise application patterns catalogue](https://martinfowler.com/eaaCatalog/)

## Use case

Use it for a partner that may commit a payment before its reply reaches the sender.

## How it works

```mermaid
flowchart LR
    accTitle: Gateway example
    N1["Send settlement with E1"]
    N2["Gateway"]
    N3["Partner"]
    N4["Gateway lookup by E1"]
    N5["Stored settlement"]
    N1 --> N2
    N2 --> N3
    N3 -->|response lost| N4
    N4 --> N5
```

## In this project

The simulated partner commits E1 and then times out. The gateway looks up E1, and two sends with that identity leave a single external record.

**Counterexample.** Sending the same 8,000-cent amount under a new identity creates another external record and raises the total to 16,000 cents.

[GatewayLooksUpIdentityAfterLostResponse](ParticipantTests.cs) · [ParticipantContracts.cs](ParticipantContracts.cs)

## Tradeoffs

- **Benefit.** The application can use one boundary for both the initial request and its recovery semantics.
- **Cost.** Safe recovery depends on stable identity and a trustworthy provider lookup or idempotency contract. A gateway cannot establish those properties by itself.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/gateway/) · [Facade](../002-facade/README.md) · [Anti-Corruption Layer](../046-anti-corruption-layer/README.md)
