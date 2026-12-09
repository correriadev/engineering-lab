# Fluent Interface

## Pattern

A fluent interface names chained operations so a call reads like the task it performs. The chain can collect configuration and defer validation until a final operation.

## Use case

Use it to describe payment test fixtures in payer, recipient, and amount terms close to the domain vocabulary.

## How it works

```mermaid
flowchart TD
    accTitle: Fluent Interface example
    N1["FluentPayment"]
    N2["From payer"]
    N3["To recipient"]
    N4["Pay amount"]
    N5["Build and validate"]
    N6["Transfer"]
    N7["Build without amount"]
    N8["Validation error"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N4 --> N5
    N5 --> N6
    N3 --> N7
    N7 --> N8
```

## In this project

A draft with only From and To fails at Build. Adding the 8,000-cent amount yields the expected transfer.

**Counterexample.** Filling a missing amount with zero hides an incomplete draft and returns a value the caller never supplied.

[FluentInterfaceRejectsMissingAmount](InitiationTests.cs) · [Initiation.cs](Initiation.cs)

## Tradeoffs

- **Benefit.** A fluent API makes a sequence of configuration choices easier to read at the call site.
- **Cost.** A chain may permit incomplete or repeated steps until validation runs. Mutable builders need a clear reuse policy.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/fluent-interface/) · [Builder](../001-builder/README.md) · [Step Builder](../023-step-builder/README.md)
