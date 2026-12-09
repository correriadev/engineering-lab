# Factory Method

## Pattern

Factory Method lets a base workflow call an overridable creation operation to obtain the product it needs. Subclasses vary the product while the workflow stays centralized.

## Use case

Use it when receipt issuers follow the same issue operation and select different display formats.

## How it works

```mermaid
flowchart LR
    accTitle: Factory Method example
    N1["Issue receipt"]
    N2["ReceiptIssuer"]
    N3["Overridable format creation"]
    N4["Concrete format"]
    N5["Formatted receipt"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N4 --> N5
```

## In this project

Two issuers choose different formats and return two representations of the same payment from the common issue workflow.

**Counterexample.** The coupled formatting helper requires a central branch for each variant. An absent combination throws.

[FactoryMethodLetsIssuerChooseFormat](InitiationTests.cs) · [Initiation.cs](Initiation.cs)

## Tradeoffs

- **Benefit.** The stable issue workflow can accommodate additional formats through new issuers.
- **Cost.** Each new variation can require another subclass. Inheritance makes construction order and dependencies harder to follow as the hierarchy grows.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/factory-method/) · [Factory](../012-factory/README.md) · [Abstract Factory](../006-abstract-factory/README.md)
