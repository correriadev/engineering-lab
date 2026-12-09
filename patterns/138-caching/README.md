# Caching

## Pattern

Caching keeps a reusable copy of data for faster reads. Expiration or invalidation determines when readers are sent back to the authoritative source.

## Use case

Use it for a receipt or status view whose readers can tolerate a bounded delay in seeing the latest balance.

## How it works

```mermaid
flowchart TD
    accTitle: Caching example
    N1["Balance view"]
    N2["Cache lookup"]
    N3{"Fresh entry?"}
    N4["Return cached display value"]
    N5["Read ledger and refresh cache"]
    N6["Authorize payment"]
    N7["Read authoritative ledger"]
    N1 --> N2
    N2 --> N3
    N3 -->|yes| N4
    N3 -->|no| N5
    N6 --> N7
```

## In this project

The in-memory cache continues returning the opening 10,000 cents after the ledger falls to 2,000. Once the entry expires, the next read returns 2,000.

**Counterexample.** Using the stale display balance to authorize another 8,000-cent payment would allow a request the ledger cannot support.

[Cached_read_expires_and_cannot_authorize_a_second_payment](TopologyTests.cs) · [Topology.cs](Topology.cs)

## Tradeoffs

- **Benefit.** Repeated reads can avoid fetching or recomputing the same data.
- **Cost.** Staleness, invalidation, and cache misses are part of the read contract. Critical write decisions need authoritative data.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/caching/) · [Proxy](../052-proxy/README.md) · [Fallback](../114-fallback/README.md)
