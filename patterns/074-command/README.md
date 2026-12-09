# Command

## Pattern

Command packages an operation and its inputs as an object. Commands can be stored, queued, and dispatched using a common contract while retaining the identity of the original request.

## Use case

Use it when a payment can be retried after an uncertain response and the executor must recognize the same intent.

## How it works

```mermaid
flowchart LR
    accTitle: Command example
    N1["TransferCommand with intent ID"]
    N2["Execute"]
    N3{"Intent already recorded?"}
    N4["Skip duplicate"]
    N5["Record effect"]
    N1 --> N2
    N2 --> N3
    N3 -->|yes| N4
    N3 -->|no| N5
```

## In this project

Executing the immutable transfer command once adds an 8,000-cent effect. Executing the same command again returns false.

**Counterexample.** Executing an otherwise equivalent command under a different intent identifier allows another 8,000-cent effect.

[CommandKeepsIdentityAcrossRetry](SettlementTests.cs) · [Settlement.cs](Settlement.cs)

## Tradeoffs

- **Benefit.** The request can travel independently of its caller and keep the same inputs and identity across retries.
- **Cost.** Command objects add types and lifecycle decisions. Deduplication still needs a safe execution boundary and retained identifiers.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/command/) · [Microservices Idempotent Consumer](../085-microservices-idempotent-consumer/README.md) · [Retry](../120-retry/README.md)
