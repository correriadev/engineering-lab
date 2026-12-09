# Bulkhead

## Pattern

A bulkhead reserves separate capacity for groups of work so congestion in one group cannot consume all resources needed by another.

[Azure Architecture Center’s Bulkhead pattern](https://learn.microsoft.com/en-us/azure/architecture/patterns/bulkhead)

## Use case

Use it to protect interactive payment reads from slow receipt export jobs.

## How it works

```mermaid
flowchart LR
    accTitle: Bulkhead example
    N1["Export requests"]
    N2["Export queue"]
    N3["Export worker"]
    N4["Payment reads"]
    N5["Payment queue"]
    N6["Payment worker"]
    N1 --> N2
    N2 --> N3
    N4 --> N5
    N5 --> N6
```

## In this project

With a shared pool, two blocked exports occupy both workers, and payment reads queue or get rejected. With separate pools, payment reads complete while the export worker remains blocked.

**Counterexample.** A shared limit across workloads lets a slow workload occupy every execution slot.

**Scope.** Blocked jobs are controlled by an explicit signal. The test reports queue and end-to-end p95 for the in-process fixture.

[Exports_cannot_take_payment_capacity](CapacityTests.cs) · [BulkheadLoad.cs](BulkheadLoad.cs)

## Tradeoffs

- **Benefit.** Capacity isolation limits the impact of a failure or burst and gives critical work a dedicated budget.
- **Cost.** Reserved slots can sit idle while another pool is saturated. Pool sizes and shared downstream limits still need tuning.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/microservices-bulkhead/) · [Thread-Pool Executor](../110-thread-pool-executor/README.md) · [Load Shedding](../117-microservices-load-shedding/README.md)
