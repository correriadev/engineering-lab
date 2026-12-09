# Strangler

## Pattern

Strangler gradually replaces parts of a system behind a routing boundary. Shadow reads can compare old and new behavior while an existing system still serves the authoritative result.

## Use case

Use it to validate a new balance projection before switching reads that currently rely on the legacy ledger.

## How it works

```mermaid
flowchart LR
    accTitle: Strangler example
    N1["Balance request"]
    N2["Migration router"]
    N3["Legacy read used for response"]
    N4["Shadow projection read"]
    N5["Compare values"]
    N6["Report agreement or drift"]
    N1 --> N2
    N2 --> N3
    N2 --> N4
    N3 --> N5
    N4 --> N5
    N5 --> N6
```

## In this project

The shadow read returns the legacy 2,000-cent balance and reports that the new projection at 1,800 differs.

**Counterexample.** Replaying the same debit into an authoritative write path twice produces two writes. A read comparison can reveal drift without repeating the financial effect.

[Shadow_reads_detect_disagreement_without_replaying_money_movement](TopologyTests.cs) · [Topology.cs](Topology.cs)

## Tradeoffs

- **Benefit.** A migration can progress capability by capability while gathering evidence for a safe cutover.
- **Cost.** Running two paths increases operational effort. Define the authority for writes, discrepancy criteria, and a cutover or rollback plan.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/strangler/) · [Feature Toggle](../139-feature-toggle/README.md) · [Microservices API Gateway](../142-microservices-api-gateway/README.md)
