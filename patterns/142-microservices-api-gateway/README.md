# Microservices API Gateway

## Pattern

An API gateway gives clients one boundary for calls to downstream services. It owns routing and edge rules while preserving the operation's identity through the hop.

## Use case

Use it to route payment initiation requests from `/instant-payments` to `/payments` with their original body and idempotency key.

## How it works

```mermaid
flowchart LR
    accTitle: Microservices API Gateway example
    N1["Client initiation"]
    N2["API gateway"]
    N3["Rewrite route to payments"]
    N4["Forward body and request identity"]
    N5["Payment service"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N4 --> N5
```

## In this project

The test forwards the request to the payments path and preserves the query, JSON body, content type, client ID, idempotency key, and correlation ID.

**Counterexample.** Generating a new key at the gateway makes a retry look like a different operation to the upstream service.

[Gateway_preserves_identity_when_routing_an_initiation](TopologyTests.cs) · [Topology.cs](Topology.cs)

## Tradeoffs

- **Benefit.** Clients depend on a stable entry point while downstream routes can change behind it.
- **Cost.** The gateway adds a hop and a failure boundary. Its forwarding rules need tests for contract data, timeouts, and header policy.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/microservices-api-gateway/) · [Ambassador](../137-ambassador/README.md) · [Backends For Frontends](../171-backends-for-frontends/README.md)
