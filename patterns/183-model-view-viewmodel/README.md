# Model-View-ViewModel

## Pattern

Model-View-ViewModel exposes presentation state and commands through an object a view can bind to. Change notifications let the view update when the view model changes.

[Martin Fowler’s GUI architecture notes](https://martinfowler.com/eaaDev/uiArchs.html)

## Use case

Use it for a payment form that disables submit after settlement while the server still validates any submitted draft.

## How it works

```mermaid
flowchart TD
    accTitle: Model-View-ViewModel example
    N1["Settlement update"]
    N2["DraftViewModel"]
    N3["CanSubmit change notification"]
    N4["Bound payment form"]
    N5["Submitted draft"]
    N6["Server balance check"]
    N7["Authoritative decision"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N5 --> N6
    N6 --> N7
```

## In this project

DraftViewModel changes CanSubmit and raises its notification after settlement. A forged 8,000-cent draft is rejected against 2,000 cents available.

**Counterexample.** Trusting the browser's enabled flag allows the forged draft to reach an unchecked path.

[Binding_updates_disabled_state_while_server_revalidates_amount](PortalTests.cs) · [Portal.cs](Portal.cs)

## Tradeoffs

- **Benefit.** Binding can keep view markup focused on display while view-model transitions stay independently testable.
- **Cost.** Binding order and notification lifetimes can make changes hard to trace. Server validation remains necessary for financial effects.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/model-view-viewmodel/) · [Model-View-Intent (MVI)](../181-model-view-intent/README.md) · [Presentation Model](../188-presentation-model/README.md)
