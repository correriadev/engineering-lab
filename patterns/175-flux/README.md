# Flux

## Pattern

Flux uses a one-way flow in which actions reach a store, the store updates state, and views read the resulting state. Rules for accepting inputs live with the store.

## Use case

Use it to make payment tracking reproducible when an older status arrives after a newer state.

## How it works

```mermaid
flowchart LR
    accTitle: Flux example
    N1["Incoming action"]
    N2["Dispatcher and store"]
    N3["Check version"]
    N4["Current view state"]
    N5["Action log"]
    N6["Replay into new store"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N2 --> N5
    N5 --> N6
```

## In this project

The store receives Settled and then an older Accepted record. Replaying the recorded arrivals in a new store reproduces the same Settled state.

**Counterexample.** A component that takes only the last arrival shows the older Accepted status.

[Logged_actions_replay_the_same_state_after_late_arrival](PortalTests.cs) · [Portal.cs](Portal.cs)

## Tradeoffs

- **Benefit.** One update path makes changes traceable and enables replay when the fixture records all inputs deterministically.
- **Cost.** Actions, versions, and store boundaries add structure. Side effects need separate handling so replay does not repeat external work.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/flux/) · [Bloc](../172-bloc/README.md) · [Model-View-Intent (MVI)](../181-model-view-intent/README.md)
