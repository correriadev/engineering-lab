# Arrange/Act/Assert

## Pattern

Arrange/Act/Assert gives a test three clear jobs. Set up the relevant state, exercise the behavior under test, and verify the observable outcome.

## Use case

Use it for a duplicate payment test that should reveal an idempotency defect independently of network failures.

## How it works

```mermaid
flowchart TD
    accTitle: Arrange/Act/Assert example
    N1["Arrange seeded account and payment ID"]
    N2["Act with duplicate initiation"]
    N3["Assert one reservation"]
    N1 --> N2
    N2 --> N3
```

## In this project

The fixture seeds 10,000 cents, submits the same intent twice, and checks that 2,000 cents remain available after one reservation.

**Counterexample.** Adding an unrelated failing network call makes the test report an I/O failure before the duplicate-input behavior is isolated.

[Isolate_duplicate_input_from_an_unrelated_network_failure](CompositionTests.cs) · [Composition.cs](Composition.cs)

## Tradeoffs

- **Benefit.** A failing assertion points to one intended observation and the setup explains what triggered it.
- **Cost.** Overusing helpers can obscure the important inputs. Multi-step behavior still needs a clear primary action and result.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/arrange-act-assert/) · [Dependency Injection](../152-dependency-injection/README.md) · [Object Mother](../161-object-mother/README.md)
