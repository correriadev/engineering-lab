# Clean Architecture

## Pattern

Clean Architecture directs source dependencies inward toward domain and application rules. External frameworks and persistence can implement boundaries defined for those rules.

[Robert C. Martin’s Clean Architecture article](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)

## Use case

Use it to test reservation constraints with ordinary values even when the deployed application accepts HTTP requests and persists state externally.

## How it works

```mermaid
flowchart LR
    accTitle: Clean Architecture example
    N1["HTTP or persistence adapter"]
    N2["Application boundary"]
    N3["Balance domain rule"]
    N4["Reservation result"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
```

## In this project

The fixture inspects Balance.Reserve and confirms its parameter is a numeric amount. The rule's contract can be exercised without an HTTP message.

**Counterexample.** A coupled rule reads money from the transport request, making request parsing a prerequisite for entering the balance logic.

**Scope.** The fixture checks one domain method signature and demonstrates a transport coupling. A larger system needs dependency checks across its layers.

[Monetary_rule_has_no_http_or_persistence_parameter](CompositionTests.cs) · [Composition.cs](Composition.cs)

## Tradeoffs

- **Benefit.** Domain rules can be tested and reused with fewer framework and deployment dependencies.
- **Cost.** Boundaries add interfaces and mapping. The useful separation depends on identifying stable domain rules and external concerns accurately.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/clean-architecture/) · [Hexagonal Architecture](../154-hexagonal-architecture/README.md) · [Onion Architecture](../162-onion-architecture/README.md)
