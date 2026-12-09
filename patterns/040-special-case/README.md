# Special Case

## Pattern

A Special Case object represents an exceptional domain condition explicitly and gives it defined behavior through the same operation as regular cases.

[Martin Fowler’s enterprise application patterns catalogue](https://martinfowler.com/eaaCatalog/)

## Use case

Use it for an external settlement outcome that is unknown after a timeout and requires reconciliation.

## How it works

```mermaid
flowchart LR
    accTitle: Special Case example
    N1["Settlement response"]
    N2["Outcome type"]
    N3["Preserve hold"]
    N4["Record debit"]
    N5["Release hold"]
    N1 --> N2
    N2 -->|unknown| N3
    N2 -->|confirmed| N4
    N2 -->|rejected| N5
```

## In this project

Applying an Unknown response to an 8,000-cent hold leaves 2,000 cents available out of 10,000. The hold remains in place.

**Counterexample.** Treating a missing response as a definitive rejection releases the hold and returns the available balance to 10,000 cents.

[SpecialCaseLeavesUncertainOutcomeReserved](PolicyTests.cs) · [Policies.cs](Policies.cs)

## Tradeoffs

- **Benefit.** Callers can handle significant domain states consistently without repeating scattered null checks.
- **Cost.** Each case needs semantics that match the surrounding workflow. A no-op may require a separate reconciliation trigger and deadline.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/special-case/) · [Null Object](../038-null-object/README.md) · [Saga](../091-saga/README.md)
