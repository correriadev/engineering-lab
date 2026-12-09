# Bloc

## Pattern

A Business Logic Component turns UI input into application state that the view can display. It keeps interaction rules, such as which submission is in progress, outside of view widgets.

## Use case

Use it to preserve one payment intent when a user clicks Submit twice before receiving confirmation.

## How it works

```mermaid
flowchart TD
    accTitle: Bloc example
    N1["Submit action"]
    N2["SubmitBloc"]
    N3{"Intent in flight?"}
    N4["Reuse intent ID"]
    N5["Create and retain intent ID"]
    N6["Matching completion"]
    N7["Clear in-flight intent"]
    N1 --> N2
    N2 --> N3
    N3 -->|yes| N4
    N3 -->|no| N5
    N6 --> N7
```

## In this project

SubmitBloc returns the same identifier on the second submit. Completing that identifier clears the in-flight state, and the next action receives a new identifier.

**Counterexample.** Generating an ID on each click makes duplicate attempts appear as separate intents.

[Double_click_keeps_intent_until_confirmation](PortalTests.cs) · [Portal.cs](Portal.cs)

## Tradeoffs

- **Benefit.** Interaction rules have one testable owner and can be exposed as explicit view state.
- **Cost.** State transitions and asynchronous completions need coordination. Local click handling also needs server-side idempotency across sessions or devices.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/bloc/) · [Flux](../175-flux/README.md) · [Model-View-Intent (MVI)](../181-model-view-intent/README.md)
