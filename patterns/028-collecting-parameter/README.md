# Collecting Parameter

## Pattern

A collecting parameter is an accumulator passed to several operations. Each operation contributes structured results, and the caller controls the accumulator's lifetime.

## Use case

Use it to report all invalid rows in a payment import, including which payment and field each issue belongs to.

## How it works

```mermaid
flowchart LR
    accTitle: Collecting Parameter example
    N1["Payment P1"]
    N2["Collect issues"]
    N3["Shared issue list"]
    N4["Payment P2"]
    N5["Report keyed by payment and field"]
    N1 --> N2
    N2 --> N3
    N4 --> N2
    N3 --> N5
```

## In this project

Validation collects an amount issue for P1 and amount and destination issues for P2 in one collection.

**Counterexample.** Reducing the issues to distinct field names collapses the two amount issues into one label and loses the row identity.

[CollectingParameterKeepsPaymentId](PolicyTests.cs) · [Policies.cs](Policies.cs)

## Tradeoffs

- **Benefit.** One pass can gather all actionable findings and leave the presentation of those findings to the caller.
- **Cost.** Contributors mutate shared state. Define ordering and ownership, especially when several workers can write results.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/collecting-parameter/) · [Notification](../037-notification/README.md) · [Collection Pipeline](../123-collection-pipeline/README.md)
