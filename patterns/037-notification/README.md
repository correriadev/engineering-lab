# Notification

## Pattern

Notification collects validation issues in a result object that the caller can inspect. It makes several expected input failures available in one response.

## Use case

Use it to validate a payment request before reserving funds and return all user-correctable problems together.

## How it works

```mermaid
flowchart LR
    accTitle: Notification example
    N1["Payment request"]
    N2["Validate destination and activity"]
    N3["Notification"]
    N4{"Issues present?"}
    N5["Report issues"]
    N6["Proceed to reservation"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N4 -->|yes| N5
    N4 -->|no| N6
```

## In this project

The test reports both missing destination and inactive status while the wallet still has the full 10,000 cents available.

**Counterexample.** A path that reserves before validating returns the first issue after reducing the available balance to 2,000 cents.

[NotificationReportsAllProblemsBeforeApplyingEffects](PolicyTests.cs) · [Policies.cs](Policies.cs)

## Tradeoffs

- **Benefit.** Callers can correct several issues per attempt, and the workflow can keep validation separate from effects.
- **Cost.** Continuing after a failed prerequisite can create misleading follow-up errors. Decide which rules can safely run together.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/notification/) · [Collecting Parameter](../028-collecting-parameter/README.md) · [Specification](../041-specification/README.md)
