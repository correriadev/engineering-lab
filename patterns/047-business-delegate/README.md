# Business Delegate

## Pattern

A business delegate gives a client a local interface for a business service. It hides service resolution details and centralizes calls that several clients need to make consistently.

## Use case

Use it when a payer app and a reconciliation portal both look up the latest destination for an instant payment key.

## How it works

```mermaid
flowchart LR
    accTitle: Business Delegate example
    N1["Payer app"]
    N2["DestinationDelegate"]
    N3["Directory"]
    N4["Reconciliation portal"]
    N5["Current destination"]
    N1 --> N2
    N2 --> N3
    N4 --> N2
    N3 --> N5
```

## In this project

The two clients call the same delegate. When the directory changes the destination from B to C, both observe C.

**Counterexample.** A copied directory in one client still returns B after the live directory changes.

[BusinessDelegateKeepsChannelResolutionConsistent](ParticipantTests.cs) · [ParticipantContracts.cs](ParticipantContracts.cs)

## Tradeoffs

- **Benefit.** Clients share a stable access point as lookup, transport, or error handling evolves.
- **Cost.** A delegate adds a layer and can obscure the cost or failure modes of a remote operation if its contract hides them.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/business-delegate/) · [Facade](../002-facade/README.md) · [Service Layer](../165-service-layer/README.md)
