# Circuit Breaker

## Pattern

A circuit breaker tracks failures to a dependency and temporarily rejects calls after a threshold is reached. A probe after a cooldown can determine whether normal traffic should resume.

[Martin Fowler’s Circuit Breaker example](https://martinfowler.com/bliki/CircuitBreaker.html)

## Use case

Use it for payment status requests when repeatedly calling an unavailable partner wastes resources and extends timeouts.

## How it works

```mermaid
stateDiagram-v2
    [*] --> Closed
    Closed --> Open: Failure reaches threshold
    Open --> Open: Reject calls before cooldown
    Open --> Probe: Cooldown elapses
    Probe --> Closed: Successful probe
    Probe --> Open: Probe fails
```

## In this project

The first failure opens the circuit. A second request is blocked before the controlled clock reaches the cooldown, and a successful later probe allows further calls.

**Counterexample.** Retrying the failing partner directly during the open period sends an additional request without waiting for recovery.

**Scope.** One controlled clock and sequential calls illustrate cooldown behavior. Concurrent probe admission is a deployment concern.

[Open_circuit_suppresses_traffic_and_probes_after_cooldown](CapacityTests.cs) · [Capacity.cs](Capacity.cs)

## Tradeoffs

- **Benefit.** Failing fast reduces repeated load on an unhealthy dependency and reserves capacity for other work.
- **Cost.** Thresholds and cooldowns affect how quickly recovery is noticed. Production breakers need a policy for concurrent probes and the error returned while open.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/circuit-breaker/) · [Fallback](../114-fallback/README.md) · [Retry](../120-retry/README.md)
