# Feature Toggle

## Pattern

A feature toggle controls which behavior is selected independently of deployment. A rollout may bind a choice to a stable key so a long-lived operation stays on its assigned path.

## Use case

Use it to introduce a new payment handler gradually while keeping retries of an existing payment on the original route.

## How it works

```mermaid
flowchart TD
    accTitle: Feature Toggle example
    N1["Payment ID"]
    N2{"Prior assignment?"}
    N3["Use pinned route"]
    N4["Evaluate rollout and store assignment"]
    N1 --> N2
    N2 -->|yes| N3
    N2 -->|no| N4
```

## In this project

A payment assigned at zero percent stays on its route after the percentage changes to 100. A new payment gets the newly enabled route.

**Counterexample.** Recalculating the route on every delivery can move the same intent to a different handler after a configuration change.

[Pin_assignment_for_a_payment_across_percentage_changes](TopologyTests.cs) · [Topology.cs](Topology.cs)

## Tradeoffs

- **Benefit.** Rollout control and rollback can happen without replacing code.
- **Cost.** A sticky assignment needs storage and an expiry policy. Old toggles and rarely used combinations can make behavior hard to test.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/feature-toggle/) · [Strategy](../042-strategy/README.md) · [Strangler](../148-strangler/README.md)
