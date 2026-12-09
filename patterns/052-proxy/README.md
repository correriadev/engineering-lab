# Proxy

## Pattern

A proxy stands in for a real operation and mediates access to it. It can enforce policies such as authorization, caching, or delayed creation before forwarding a call.

## Use case

Use it to cache payment receipts where the caller and document owner must be checked on every read.

## How it works

```mermaid
flowchart LR
    accTitle: Proxy example
    N1["Receipt request"]
    N2{"Owner check?"}
    N3["Cache by owner and document"]
    N4["Reject"]
    N5["Load receipt"]
    N1 --> N2
    N2 -->|authorized| N3
    N2 -->|denied| N4
    N3 -->|miss| N5
```

## In this project

ReceiptProxy reuses a same-owner lookup for P1, denies a wrong-owner request, and separately loads P2 for its owner.

**Counterexample.** A single global cache entry returns the same content for two different receipt IDs.

[ProxyPartitionsCacheByDocumentAndOwner](ParticipantTests.cs) · [ParticipantContracts.cs](ParticipantContracts.cs)

## Tradeoffs

- **Benefit.** The accessor centralizes caching and ownership checks while leaving the underlying fetch operation focused on retrieval.
- **Cost.** A complete cache key, invalidation policy, and authorization order are correctness requirements. An incomplete key can expose the wrong data.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/proxy/) · [Virtual Proxy](../056-virtual-proxy/README.md) · [Caching](../138-caching/README.md)
