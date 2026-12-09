# Dynamic Proxy

## Pattern

A dynamic proxy implements an interface through a runtime-generated interceptor. Interception can observe or modify calls while delegating the original operation to its target.

## Use case

Use it to trace many partner status methods through one interface wrapper while preserving cancellation and errors.

## How it works

```mermaid
flowchart LR
    accTitle: Dynamic Proxy example
    N1["Caller"]
    N2["Generated proxy"]
    N3["Record method"]
    N4["Invoke target"]
    N5["Propagate cancellation"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N4 -->|canceled| N5
```

## In this project

The tracing proxy records the Lookup method, and the canceled token still produces an OperationCanceledException in the caller.

**Counterexample.** A wrapper that suppresses cancellation returns a settled result even though the operation was canceled.

[DynamicProxyPreservesCancellationAndObservesCall](ParticipantTests.cs) · [ParticipantContracts.cs](ParticipantContracts.cs)

## Tradeoffs

- **Benefit.** One interception policy can apply consistently to multiple interface methods.
- **Cost.** Reflection and runtime dispatch add overhead and can obscure the call path. Exception unwrapping and cancellation semantics need tests.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/dynamic-proxy/) · [Decorator](../031-decorator/README.md) · [Proxy](../052-proxy/README.md)
