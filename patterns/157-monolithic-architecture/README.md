# Monolithic Architecture

## Pattern

A monolith deploys several application capabilities together as one application. It can still use module boundaries to give data and rules clear owners.

## Use case

Use it for a small payment application whose command and statement modules can share one domain owner in the same host.

## How it works

```mermaid
flowchart LR
    accTitle: Monolithic Architecture example
    N1["Payment module"]
    N2["Account owner"]
    N3["Statement module"]
    N4["Authoritative balance"]
    N1 --> N2
    N3 --> N2
    N2 --> N4
```

## In this project

The statement shows 2,000 cents after the payment module reserves 8,000 through the shared accounts component.

**Counterexample.** Writing to an unguarded shared table can make the balance negative, while the owning account rejects the equivalent reservation.

[Modules_in_one_host_share_an_authoritative_balance_through_its_owner](CompositionTests.cs) · [Composition.cs](Composition.cs)

## Tradeoffs

- **Benefit.** Modules can call one another in process and deploy together without distributed coordination for every operation.
- **Cost.** Deployments and scaling are shared, and a process failure can affect every module. Clear ownership prevents the single host from becoming a single unstructured code path.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/monolithic-architecture/) · [Layered Architecture](../155-layered-architecture/README.md) · [Service Layer](../165-service-layer/README.md)
