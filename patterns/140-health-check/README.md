# Health Check

## Pattern

A health check exposes a signal about a process or capability. Liveness, readiness to accept work, and readiness to deliver work can describe different operational conditions.

## Use case

Use it for a producer that can persist payment and outbox records while its broker connection is down.

## How it works

```mermaid
flowchart LR
    accTitle: Health Check example
    N1["Process state"]
    N2["Liveness"]
    N3["Process and database"]
    N4["Acceptance readiness"]
    N5["Process database and broker"]
    N6["Delivery readiness"]
    N1 --> N2
    N3 --> N4
    N5 --> N6
```

## In this project

With a live process and writable database, the test reports acceptance ready and delivery unavailable during a broker outage.

**Counterexample.** Restarting the process whenever any dependency is unavailable can interrupt healthy work without restoring the dependency.

**Scope.** The check evaluates an in-memory health model for one combination of process, database, and broker state.

[Outbox_can_accept_writes_during_an_isolated_broker_outage](TopologyTests.cs) · [Topology.cs](Topology.cs)

## Tradeoffs

- **Benefit.** Specific health signals let operators route or suspend the right activity.
- **Cost.** Probe thresholds and semantics must match what the system can safely do. Complex or expensive probes can become a source of load.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/health-check/) · [Sidecar](../004-sidecar/README.md) · [Circuit Breaker](../113-circuit-breaker/README.md)
