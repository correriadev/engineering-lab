# Intercepting Filter

## Pattern

Intercepting Filter wraps request handling in ordered stages for concerns such as masking, logging, or authentication. The stage order determines which data each stage receives.

## Use case

Use it to log a correlation ID while preventing sensitive payment keys from entering logs, including when the handler fails.

## How it works

```mermaid
flowchart LR
    accTitle: Intercepting Filter example
    N1["Request"]
    N2["Mask sensitive key"]
    N3["Log correlation and redacted value"]
    N4["Handler"]
    N5["Propagate error"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N4 -->|exception| N5
```

## In this project

Masking before logging records the correlation ID with a redacted key, and the original handler exception still reaches the caller.

**Counterexample.** Reversing the filters logs the synthetic key before the masking stage executes.

[Log_receives_redacted_data_even_when_handler_fails](PortalTests.cs) · [Portal.cs](Portal.cs)

## Tradeoffs

- **Benefit.** Cross-cutting processing can be composed and tested separately from the handler.
- **Cost.** Ordering and exception behavior are part of the contract. Stages that mutate data or produce effects need clear prerequisites.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/intercepting-filter/) · [Chain of Responsibility](../027-chain-of-responsibility/README.md) · [Front Controller](../176-front-controller/README.md)
