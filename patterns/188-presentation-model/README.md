# Presentation Model

## Pattern

A Presentation Model captures the values and decisions needed to render a screen independently of view widgets. It maps domain data to values with presentation meaning.

[Martin Fowler’s enterprise application patterns catalogue](https://martinfowler.com/eaaCatalog/)

## Use case

Use it for tracking text that tells the payer whether authorization is awaiting confirmation or the payment is confirmed.

## How it works

```mermaid
flowchart LR
    accTitle: Presentation Model example
    N1["Payment status and observation time"]
    N2["TrackingText projection"]
    N3["Awaiting confirmation"]
    N4["Payment confirmed"]
    N1 --> N2
    N2 -->|accepted| N3
    N2 -->|settled| N4
```

## In this project

TrackingText uses the domain status to produce different labels for Accepted and Settled. The result also carries the observation time.

**Counterexample.** Using the presence of a payment identifier to display Payment confirmed confuses local acceptance with external confirmation.

[Local_acceptance_and_confirmation_have_different_customer_text](PortalTests.cs) · [Portal.cs](Portal.cs)

## Tradeoffs

- **Benefit.** Presentation mappings become deterministic functions that can be tested without a rendered screen.
- **Cost.** Model and view assembly add structure. Domain facts and display decisions need separate ownership as the screen grows.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/presentation-model/) · [Model-View-Presenter (MVP)](../182-model-view-presenter/README.md) · [Model-View-ViewModel](../183-model-view-viewmodel/README.md)
