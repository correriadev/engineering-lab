# Naked Objects

## Pattern

Naked Objects derives a UI from explicit domain objects and their exposed operations. The projection needs a defined way to select which properties and commands are user-visible.

## Use case

Use it for an administrative screen that derives allowed actions from a domain model.

## How it works

```mermaid
flowchart LR
    accTitle: Naked Objects example
    N1["Domain object"]
    N2["Select explicitly exposed actions"]
    N3["Generated action list"]
    N4["Refresh command"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
```

## In this project

The operator action list exposes Refresh. Raw reflection also finds a Balance setter that the screen should not offer.

**Counterexample.** Treating every public member as a UI action exposes mutation details that were never part of the operator workflow.

[Only_explicit_operator_actions_appear_on_administrative_screen](PortalTests.cs) · [Portal.cs](Portal.cs)

## Tradeoffs

- **Benefit.** Shared conventions can produce consistent screens from domain contracts without bespoke UI wiring for every object.
- **Cost.** Generic screens need deliberate authorization and exposure metadata. Complex tasks can require purpose-built interactions.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/naked-objects/) · [Model-View-Controller (MVC)](../180-model-view-controller/README.md) · [View Helper](../193-view-helper/README.md)
