# Layered Architecture

## Pattern

Layered Architecture divides concerns into layers with defined responsibilities and dependencies. Presentations call application or service operations, which obtain state through lower layers.

## Use case

Use it to show a receipt balance through a read-only statement service while keeping financial changes in the domain workflow.

## How it works

```mermaid
flowchart LR
    accTitle: Layered Architecture example
    N1["Receipt page"]
    N2["Statement service"]
    N3["Account data"]
    N4["Available balance"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
```

## In this project

ReceiptPage reads the 10,000-cent balance via StatementLayer.

**Counterexample.** A rendering bypass reaches the account directly and reserves 100 cents, leaving 9,900 after what should have been a read.

[Presentation_obtains_available_balance_via_read_only_service](CompositionTests.cs) · [Composition.cs](Composition.cs)

## Tradeoffs

- **Benefit.** Layer contracts give business, data, and presentation responsibilities distinct owners.
- **Cost.** Extra hops can add boilerplate, and unrestricted bypasses can defeat the separation. Define where transactions and domain rules live.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/layered-architecture/) · [Monolithic Architecture](../157-monolithic-architecture/README.md) · [Service Layer](../165-service-layer/README.md)
