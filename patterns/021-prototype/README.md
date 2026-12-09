# Prototype

## Pattern

Prototype creates a new object by copying a configured instance. The copy operation chooses which data can be shared and which mutable state needs independent ownership.

## Use case

Use it to start a payment draft from a saved draft while keeping editable notes independent.

## How it works

```mermaid
flowchart LR
    accTitle: Prototype example
    N1["Existing draft"]
    N2["CopyTo with new destination"]
    N3["New draft"]
    N4["Existing notes"]
    N5["Copy list"]
    N6["Independent notes"]
    N1 --> N2
    N2 --> N3
    N4 --> N5
    N5 --> N6
    N6 --> N3
```

## In this project

Draft.CopyTo changes the destination and creates a separate note list. Appending a note to the copy leaves the original with one note.

**Counterexample.** A shallow record copy retains the original list. Clearing notes through the copy also clears the original.

[PrototypeCopiesMutableNotes](InitiationTests.cs) · [Initiation.cs](Initiation.cs)

## Tradeoffs

- **Benefit.** Cloning reuses an already configured starting point and makes ownership decisions explicit.
- **Cost.** Nested references, identifiers, and live handles may need special treatment. Deep copies can be expensive and can accidentally duplicate identity.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/prototype/) · [Builder](../001-builder/README.md) · [Immutable](../016-immutable/README.md)
