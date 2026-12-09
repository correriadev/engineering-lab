# Model-View-Presenter (MVP)

## Pattern

Model-View-Presenter puts presentation decisions in a presenter that talks to a view through an interface. The view handles display, and the presenter maps inputs to display actions.

[Martin Fowler’s GUI architecture notes](https://martinfowler.com/eaaDev/uiArchs.html)

## Use case

Use it for an operator screen that must show either a reconciliation result or a useful empty state.

## How it works

```mermaid
flowchart LR
    accTitle: Model-View-Presenter (MVP) example
    N1["Optional payment data"]
    N2["Presenter"]
    N3["Choose empty or status text"]
    N4["View interface"]
    N5["Display chosen text"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N4 --> N5
```

## In this project

ReconciliationPresenter sends no data and then settled to a fake view as its inputs change.

**Counterexample.** A rendering path that depends directly on a live view or DOM fails when that environment is absent.

[Presenter_handles_missing_data_without_a_browser](PortalTests.cs) · [Portal.cs](Portal.cs)

## Tradeoffs

- **Benefit.** Presentation decisions can be exercised in a small test without starting a UI.
- **Cost.** The presenter and view interface add wiring and can become verbose if the interface mirrors individual widgets.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/model-view-presenter/) · [Model-View-Controller (MVC)](../180-model-view-controller/README.md) · [Model-View-ViewModel](../183-model-view-viewmodel/README.md)
