# Backends For Frontends

## Pattern

Backends for Frontends gives each client experience a backend tailored to its data and interaction needs. The backends can adapt the presentation while sharing authoritative domain services.

## Use case

Use it when payers need a compact status card and operators need additional reconciliation metadata.

## How it works

```mermaid
flowchart LR
    accTitle: Backends For Frontends example
    N1["Authoritative payment status"]
    N2["Payer backend"]
    N3["Compact customer card"]
    N4["Operations backend"]
    N5["Operator card with revision"]
    N1 --> N2
    N2 --> N3
    N1 --> N4
    N4 --> N5
```

## In this project

The payer and operations projections expose the same payment status. The operations card also includes the version as its revision.

**Counterexample.** Inferring settlement from a positive amount in one client backend produces a status that disagrees with the shared payment record.

[Payer_and_operator_share_the_same_authoritative_payment_status](PortalTests.cs) · [Portal.cs](Portal.cs)

## Tradeoffs

- **Benefit.** Each interface can request the payload it needs and evolve its presentation contract independently.
- **Cost.** More backends increase operational and maintenance work. Shared rules need an authoritative owner or they can drift between clients.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/backends-for-frontends/) · [Microservices API Gateway](../142-microservices-api-gateway/README.md) · [Microservices Aggregator](../178-microservices-aggregrator/README.md)
