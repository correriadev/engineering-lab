# Server Session

## Pattern

Server Session retains interaction state on the server and uses a client token or session ID to find it. A resumable workflow can associate several sessions with one logical intent.

[Martin Fowler’s enterprise application patterns catalogue](https://martinfowler.com/eaaCatalog/)

## Use case

Use it when a payer starts a draft on one device and later resumes it on another.

## How it works

```mermaid
flowchart LR
    accTitle: Server Session example
    N1["Mobile session"]
    N2["Draft for shared intent"]
    N3["Desktop session"]
    N4["Check submitted intents"]
    N5["Admit at most once"]
    N1 --> N2
    N3 --> N2
    N2 --> N4
    N4 --> N5
```

## In this project

Mobile and desktop sessions store drafts for the same payment ID. Only the first submission succeeds, and the fixture records one submitted intent.

**Counterexample.** Deduplicating by session ID permits both sessions to submit 8,000 cents, giving a combined amount of 16,000 cents.

**Scope.** Session and intent records are in memory for the exercise. Production coordination across replicas requires shared storage.

[Resuming_same_intent_on_two_devices_preserves_single_submission](PortalTests.cs) · [Portal.cs](Portal.cs)

## Tradeoffs

- **Benefit.** The server can coordinate progress across clients using authoritative session or intent state.
- **Cost.** Session expiry, concurrent edits, and storage lifecycle need clear rules. Deduplication across devices needs a key shared by the logical operation.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/server-session/) · [Microservices Idempotent Consumer](../085-microservices-idempotent-consumer/README.md) · [Client Session](../173-client-session/README.md)
