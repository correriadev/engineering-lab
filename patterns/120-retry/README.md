# Retry

## Pattern

Retry repeats an operation after a failure that may be transient. A bounded retry policy needs to preserve logical identity and honor cancellation.

## Use case

Use it when a partner may commit a settlement and then lose the response, and the partner recognizes repeat attempts by a stable identifier.

## How it works

```mermaid
flowchart LR
    accTitle: Retry example
    N1["Call with stable P1"]
    N2["Partner operation"]
    N3["Return result"]
    N4["Stop attempts"]
    N1 --> N2
    N2 -->|transient failure and budget remains| N1
    N2 -->|success| N3
    N2 -->|canceled| N4
```

## In this project

Two attempts with P1 leave one identity in the simulated partner. Canceling a later in-flight call stops it after one attempt.

**Counterexample.** Generating a fresh ID for each attempt records two operations for one intended payment.

[Retry_keeps_identity_across_loss_after_commit](CapacityTests.cs) · [Capacity.cs](Capacity.cs)

## Tradeoffs

- **Benefit.** A transient failure can recover automatically while stable identity protects the logical operation.
- **Cost.** Retries consume time and capacity and can amplify outages. Attempt budgets, delays, cancellation, and deduplication need to fit the dependency.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/retry/) · [Microservices Idempotent Consumer](../085-microservices-idempotent-consumer/README.md) · [Circuit Breaker](../113-circuit-breaker/README.md)
