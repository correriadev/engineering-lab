# Context Object

## Pattern

A context object carries information associated with one operation, such as its correlation identifier and deadline. It travels with the call across boundaries.

## Use case

Use it for concurrent settlement requests whose logs and time budgets must remain attached to the original request.

## How it works

```mermaid
flowchart LR
    accTitle: Context Object example
    N1["Request A"]
    N2["Context with trace-a"]
    N3["Callback A"]
    N4["Request B"]
    N5["Context with trace-b"]
    N6["Callback B"]
    N1 --> N2
    N2 --> N3
    N4 --> N5
    N5 --> N6
```

## In this project

The two requests interleave. Reading each request's own context preserves trace-a and trace-b in their respective calls.

**Counterexample.** A shared mutable context is overwritten by the later request. The first call then observes trace-b through the shared variable.

[ContextObjectPreservesInterleavedRequests](ParticipantTests.cs) · [ParticipantContracts.cs](ParticipantContracts.cs)

## Tradeoffs

- **Benefit.** Request metadata stays explicit and can be forwarded without changing business payloads.
- **Cost.** A context can become a bag of incidental dependencies. Keep its lifetime and allowed fields tied to one operation.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/context-object/) · [Callback](../097-callback/README.md) · [Thread-Specific Storage](../111-thread-specific-storage/README.md)
