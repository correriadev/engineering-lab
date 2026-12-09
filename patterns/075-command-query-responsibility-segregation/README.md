# Command Query Responsibility Segregation (CQRS)

## Pattern

Command Query Responsibility Segregation separates the model that decides and performs writes from the model that serves reads. A projection can be updated after the authoritative change, so the two views can temporarily differ.

## Use case

Use it for balance views that need fast lookup while the command side must always enforce reservations against authoritative funds.

## How it works

```mermaid
flowchart LR
    accTitle: Command Query Responsibility Segregation (CQRS) example
    N1["Reserve command"]
    N2["Authoritative wallet"]
    N3["Settlement change"]
    N4["Read projection"]
    N5["Balance query"]
    N6["Authorization decision"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N5 --> N4
    N2 --> N6
```

## In this project

A stale view appears to have enough funds for a 5,000-cent reservation. The wallet rejects the command and the projection catches up when it receives the settlement.

**Counterexample.** Authorizing from the lagging balance can accept a reservation that the authoritative wallet cannot support.

[CqrsDoesNotAuthorizeFromLaggingProjection](SettlementTests.cs) · [Policies.cs](Policies.cs) · [Settlement.cs](Settlement.cs)

## Tradeoffs

- **Benefit.** Read and write models can optimize their schemas and responsibilities independently.
- **Cost.** Projection lag, rebuilding, and consistency-aware interfaces add operational complexity.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/command-query-responsibility-segregation/) · [Event Sourcing](../082-event-sourcing/README.md) · [Caching](../138-caching/README.md)
