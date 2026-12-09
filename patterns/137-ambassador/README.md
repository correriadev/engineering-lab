# Ambassador

## Pattern

An ambassador mediates communications on behalf of an application. A colocated proxy can own transport details such as forwarding, connection policy, and bounded attempts.

## Use case

Use it when a payment client and its outbound proxy both handle failures and need to share one request budget.

## How it works

```mermaid
flowchart LR
    accTitle: Ambassador example
    N1["Payment client"]
    N2["Ambassador"]
    N3["Spend shared attempt budget"]
    N4["Forward to partner"]
    N5["Return failure"]
    N1 --> N2
    N2 --> N3
    N3 -->|available| N4
    N3 -->|exhausted| N5
```

## In this project

Three client calls through the simulated proxy produce two deliveries with a shared budget. Resetting the budget for each call produces six deliveries.

**Counterexample.** Giving each layer fresh attempts multiplies calls during the same dependency failure.

**Scope.** The transport is a counting delegate that returns Service Unavailable. This exercises the budget without starting a proxy container.

[Client_and_egress_proxy_share_attempt_budget](TopologyTests.cs) · [Topology.cs](Topology.cs)

## Tradeoffs

- **Benefit.** Common egress policy can be reused without embedding it in each application instance.
- **Cost.** The proxy adds resources and an extra failure boundary. Attempt ownership, telemetry, and timeout budgets must be coordinated with callers.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/ambassador/) · [Sidecar](../004-sidecar/README.md) · [Microservices API Gateway](../142-microservices-api-gateway/README.md)
