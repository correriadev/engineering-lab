# Builder

## Pattern

Builder separates the steps that collect construction options from creation of the finished object. A reusable builder can accumulate changes while each call to Build produces a snapshot with its own lifetime.

## Use case

Use it for receipts with required payment details and optional notes, where the same draft may produce several independent versions.

## How it works

```mermaid
sequenceDiagram
    participant C as Caller
    participant B as ReceiptBuilder
    C->>B: Add first note and build
    B-->>C: Receipt A with a snapshot of one note
    C->>B: Add second note and build
    B-->>C: Receipt B with a snapshot of two notes
    Note over C,B: Receipt A still has one note
```

## In this project

ReceiptBuilder builds a receipt with one note. The test reuses the builder to add a second note and checks that the first receipt still has exactly its original note.

**Counterexample.** SharedNotesBuilder passes its mutable list into the receipt. A later call to Add changes the notes visible on the earlier receipt.

[BuilderKeepsFirstPaymentIndependent](InitiationTests.cs) · [Initiation.cs](Initiation.cs)

## Tradeoffs

- **Benefit.** Callers can express optional construction steps clearly and reuse a partially configured builder.
- **Cost.** The builder needs an explicit ownership policy for mutable fields. Copying collections on each build increases allocation.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/builder/) · [Step Builder](../023-step-builder/README.md) · [Prototype](../021-prototype/README.md)
