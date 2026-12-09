# Service Layer

## Pattern

A Service Layer defines the application's available operations and coordinates domain and persistence work for each operation. It gives callers stable command and query boundaries.

[Martin Fowler’s enterprise application patterns catalogue](https://martinfowler.com/eaaCatalog/)

## Use case

Use it to start a payment with a stable idempotency key and read the account through a separate read operation.

## How it works

```mermaid
flowchart TD
    accTitle: Service Layer example
    N1["Initiation command"]
    N2["PaymentService"]
    N3["Verify intent key"]
    N4["Reserve funds"]
    N5["Balance query"]
    N6["StatementLayer"]
    N7["Read available cents"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N5 --> N6
    N6 --> N7
```

## In this project

Initiating the 8,000-cent payment leaves 2,000 cents. Reusing the key with a different amount is rejected, and reading the statement preserves the balance.

**Counterexample.** A query that reserves 50 cents as a hidden side effect changes the balance to 1,950 cents.

[Initiation_enforces_immutable_intent_and_lookup_has_no_money_effect](CompositionTests.cs) · [Composition.cs](Composition.cs)

## Tradeoffs

- **Benefit.** Use-case boundaries centralize orchestration, transaction rules, and intent checks.
- **Cost.** Service methods can become large or bury domain policy if they own every decision. Keep rules with their domain owners and specify which calls change state.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/service-layer/) · [Transaction Script](../044-transaction-script/README.md) · [Session Facade](../191-session-facade/README.md)
