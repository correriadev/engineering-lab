# Virtual Proxy

## Pattern

A virtual proxy represents a costly object before creating or loading it. It resolves the real object on demand and can reuse that result for later accesses.

## Use case

Use it for a page of receipt references where users normally open only a few of the documents.

## How it works

```mermaid
flowchart LR
    accTitle: Virtual Proxy example
    N1["Receipt list"]
    N2["Build unresolved proxies"]
    N3["Open receipt 77"]
    N4{"First access?"}
    N5["Fetch and keep receipt"]
    N6["Return retained receipt"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N4 -->|yes| N5
    N4 -->|no| N6
```

## In this project

Creating 100 VirtualReceipt entries performs zero fetches. Opening receipt 77 twice causes one fetch and returns the same content both times.

**Counterexample.** Eagerly loading the entire page adds 100 reads even when the user needs only one receipt.

[VirtualProxyDefersDocumentLoad](ParticipantTests.cs) · [ParticipantContracts.cs](ParticipantContracts.cs)

## Tradeoffs

- **Benefit.** Deferring work reduces unnecessary initial I/O and memory use.
- **Cost.** First access pays the load cost. Expiration, errors, and concurrent first accesses need intentional behavior.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/virtual-proxy/) · [Proxy](../052-proxy/README.md) · [Lazy Loading](../062-lazy-loading/README.md)
