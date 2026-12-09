# Facade

## Pattern

A facade gives a caller one operation that coordinates several subsystem calls. It defines the supported result and how partial data appears at that boundary.

## Use case

Use it for a payment status endpoint that also looks up an optional receipt. A caller can display settlement even when the receipt is unavailable.

## How it works

```mermaid
flowchart LR
    accTitle: Facade example
    N1["Caller"]
    N2["QueryFacade"]
    N3["Settlement status"]
    N4["Receipt lookup"]
    N5["Summary"]
    N1 --> N2
    N2 --> N3
    N2 --> N4
    N3 --> N5
    N4 --> N5
```

## In this project

QueryFacade gets a settled outcome from a status port while its receipt lookup returns null. The returned summary preserves both facts.

**Counterexample.** Filling the missing receipt with a fabricated value hides whether a document was retrieved.

[FacadeExposesMissingReceipt](ParticipantTests.cs) · [ParticipantContracts.cs](ParticipantContracts.cs)

## Tradeoffs

- **Benefit.** One entry point centralizes sequencing and translates subsystem details into a stable response.
- **Cost.** The facade owns decisions about errors, partial results, and timeouts. Accumulating unrelated use cases makes it harder to change.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/facade/) · [Gateway](../051-gateway/README.md) · [Session Facade](../191-session-facade/README.md)
