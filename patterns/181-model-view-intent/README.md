# Model-View-Intent (MVI)

## Pattern

Model-View-Intent represents user or system actions as intents and applies their outcomes to view state through a defined update path. Ordering rules can prevent old responses from replacing newer state.

## Use case

Use it for a tracking screen that can send a second refresh while the first is still in flight.

## How it works

```mermaid
flowchart LR
    accTitle: Model-View-Intent (MVI) example
    N1["Reload intent"]
    N2["Assign request number"]
    N3["Fetch status"]
    N4{"Response for current request?"}
    N5["Update model and render"]
    N6["Keep newer state"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N4 -->|yes| N5
    N4 -->|stale| N6
```

## In this project

Two reloads receive distinct request numbers. The newer confirmation arrives first, and the older response cannot replace it.

**Counterexample.** Replacing the current view with every response in arrival order displays the older Accepted state last.

[Older_reload_cannot_replace_newer_confirmation](PortalTests.cs) · [Portal.cs](Portal.cs)

## Tradeoffs

- **Benefit.** Explicit intents and state transitions make asynchronous UI updates easier to test and reason about.
- **Cost.** Request ordering and cancellation add state to the model. A local sequence still needs to respect the authority and version of remote data.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/model-view-intent/) · [Bloc](../172-bloc/README.md) · [Flux](../175-flux/README.md)
