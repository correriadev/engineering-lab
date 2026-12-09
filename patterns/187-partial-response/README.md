# Partial Response

## Pattern

A partial response projects the fields a client requests while retaining required fields such as identity. The projection can skip expensive work for omitted fields.

## Use case

Use it for a status-only payment query where fetching the full receipt document would add an unnecessary read.

## How it works

```mermaid
flowchart LR
    accTitle: Partial Response example
    N1["Requested fields"]
    N2["Choose response projection"]
    N3["Include required payment ID"]
    N4["Include requested status"]
    N5["Fetch document"]
    N1 --> N2
    N2 --> N3
    N2 --> N4
    N2 -->|document requested| N5
```

## In this project

Requesting only status still returns payment ID p1 and performs zero document reads.

**Counterexample.** Loading the full document and removing it just before serialization incurs the read even when the response omits it.

[Unrequested_document_is_never_loaded_and_identity_is_mandatory](PortalTests.cs) · [Portal.cs](Portal.cs)

## Tradeoffs

- **Benefit.** Field selection reduces response size and can reduce underlying work when applied before fetching.
- **Cost.** Allowed fields, required metadata, and authorization need an explicit contract. Many shapes can complicate cache keys and tests.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/partial-response/) · [Data Transfer Object (DTO)](../049-data-transfer-object/README.md) · [Lazy Loading](../062-lazy-loading/README.md)
