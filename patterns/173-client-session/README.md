# Client Session

## Pattern

Client Session stores session state on the client and sends it back when an operation needs it. The server validates any claims from this state before using them to make decisions.

[Martin Fowler’s enterprise application patterns catalogue](https://martinfowler.com/eaaCatalog/)

## Use case

Use it to resume a payer's draft from browser storage after navigating away.

## How it works

```mermaid
flowchart LR
    accTitle: Client Session example
    N1["Browser draft JSON"]
    N2["Parse draft"]
    N3["Validate against current balance"]
    N4["Restore draft"]
    N5["Reject draft"]
    N1 --> N2
    N2 --> N3
    N3 -->|enough funds| N4
    N3 -->|insufficient funds| N5
```

## In this project

Restoring an 8,000-cent draft succeeds against 10,000 cents available and fails against 2,000 cents available.

**Counterexample.** Parsing the cached draft and trusting its amount can admit a request that exceeds the live balance.

[Browser_draft_must_be_revalidated_against_server_balance](PortalTests.cs) · [Portal.cs](Portal.cs)

## Tradeoffs

- **Benefit.** Drafts can survive navigation without a server-side session record for every edit.
- **Cost.** Client data may be stale or modified and can increase payload size. Keep sensitive data and authoritative decisions on the appropriate side of the boundary.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/client-session/) · [Bloc](../172-bloc/README.md) · [Server Session](../189-server-session/README.md)
