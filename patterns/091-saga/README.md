# Saga

## Pattern

A saga coordinates a business operation through multiple steps and uses domain-specific compensations for steps that need to be reversed. An ambiguous step outcome needs resolution before choosing a compensation.

[Chris Richardson’s Saga pattern](https://microservices.io/patterns/data/saga.html)

## Use case

Use it when a local reservation and external settlement are separate steps with different commit boundaries.

## How it works

```mermaid
flowchart LR
    accTitle: Saga example
    N1["Reserve funds"]
    N2["Request settlement"]
    N3{"Outcome?"}
    N4["Keep hold and reconcile"]
    N5["Confirm debit"]
    N6["Release hold"]
    N1 --> N2
    N2 --> N3
    N3 -->|unknown| N4
    N4 --> N3
    N3 -->|confirmed| N5
    N3 -->|rejected| N6
```

## In this project

The fixture keeps the hold through an unknown outcome and debits the 8,000 cents after confirmation, leaving 2,000 cents available.

**Counterexample.** Releasing the hold early as if the unknown outcome were rejection causes a later confirmation to fail.

[SagaDoesNotCompensateAnUnknownOutcome](SettlementTests.cs) · [Policies.cs](Policies.cs)

## Tradeoffs

- **Benefit.** Steps can have independent transaction boundaries while the workflow records how to move forward or compensate.
- **Cost.** Compensation is another business operation, with a cost and possible failure. Unknown outcomes need reconciliation and durable progress in production.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/saga/) · [Transactional Outbox](../003-outbox/README.md) · [Commander](../076-commander/README.md)
