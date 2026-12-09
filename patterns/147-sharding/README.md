# Sharding

## Pattern

Sharding partitions a dataset into independently addressed groups using a routing key. The key needs to spread expected traffic and support the access patterns the system serves.

## Use case

Use it to split statement data by account when many payments share common amounts.

## How it works

```mermaid
flowchart LR
    accTitle: Sharding example
    N1["Statement row"]
    N2["Route by account"]
    N3["Assigned partition"]
    N4["Local subtotal"]
    N5["Combine partition totals"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N4 --> N5
```

## In this project

The in-memory partition exercise distributes account-keyed entries across four partitions and preserves the 160,000-cent total.

**Counterexample.** Partitioning all twenty equal 8,000-cent values by amount sends them to one group.

**Scope.** The partitions are in-memory collections. Distributed placement and resharding belong to the deployment design.

[Repeated_amounts_spread_across_account_partitions](TopologyTests.cs) · [Topology.cs](Topology.cs)

## Tradeoffs

- **Benefit.** Independent partitions can distribute storage and work when the key matches the data distribution.
- **Cost.** Hot accounts, cross-shard queries, and repartitioning require additional design. Routing decisions become part of the storage contract.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/sharding/) · [Fork/Join](../099-fork-join/README.md) · [Spatial Partition](../134-spatial-partition/README.md)
