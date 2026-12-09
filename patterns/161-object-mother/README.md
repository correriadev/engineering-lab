# Object Mother

## Pattern

Object Mother is a fixture factory with named constructors for common scenarios. Each call can produce a fresh, realistic object graph for the test to modify.

## Use case

Use it to create a payment in reconciliation with a known wallet balance in several tests.

## How it works

```mermaid
flowchart LR
    accTitle: Object Mother example
    N1["PaymentFixture.Pending"]
    N2["Fresh fixture A"]
    N3["Fresh fixture B"]
    N4["Reserve from A"]
    N5["A changes"]
    N6["Starting balance remains available"]
    N1 --> N2
    N1 --> N3
    N4 --> N5
    N3 --> N6
```

## In this project

Two Pending fixtures both start with 10,000 cents. Reserving funds in one leaves the other's balance unchanged and its status reconciling.

**Counterexample.** Reusing the same fixture object shares the updated 2,000-cent balance with another caller.

[Two_pending_fixtures_have_independent_balances](CompositionTests.cs) · [Composition.cs](Composition.cs)

## Tradeoffs

- **Benefit.** Standard fixtures keep setup focused on the scenario and reduce repetition.
- **Cost.** Hidden defaults can obscure which details matter. A growing fixture factory needs clear names and independent mutable state.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/object-mother/) · [Builder](../001-builder/README.md) · [Arrange/Act/Assert](../149-arrange-act-assert/README.md)
