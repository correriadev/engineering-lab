# Microservices Pattern - Self-Registration

## Pattern

Self-Registration has a service instance announce its own address or presence to a registry. Periodic renewal helps discovery exclude instances that disappeared without deregistering.

## Use case

Use it for settlement workers whose instances start and stop independently and need to remain discoverable only while healthy.

## How it works

```mermaid
flowchart LR
    accTitle: Microservices Pattern - Self-Registration example
    N1["Worker instance"]
    N2["Register or renew lease"]
    N3["Worker directory"]
    N4["Discovery request"]
    N5["Active leases only"]
    N1 --> N2
    N2 --> N3
    N4 --> N3
    N3 --> N5
```

## In this project

Worker A's registration has expired at the test's lookup time, and worker B remains active after renewal.

**Counterexample.** A set of registrations with no expiry still advertises A after it stops renewing.

[Only_workers_that_renewed_their_lease_remain_discoverable](TopologyTests.cs) · [Topology.cs](Topology.cs)

## Tradeoffs

- **Benefit.** Instances can join or leave dynamically without editing a static address list.
- **Cost.** Renewal intervals and expiry affect failover speed and false removals. Registration permissions and registry availability also matter.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/microservices-self-registration/) · [Health Check](../140-health-check/README.md) · [Registry](../146-registry/README.md)
