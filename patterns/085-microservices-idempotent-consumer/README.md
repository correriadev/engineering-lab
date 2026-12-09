# Microservices Idempotent Consumer

## Pattern

An idempotent consumer makes repeated deliveries of the same logical event have the same effect as one delivery. A durable processed-event marker can be committed with the business update.

[Chris Richardson’s Idempotent Consumer pattern](https://microservices.io/patterns/communication-style/idempotent-consumer.html)

## Use case

Use it for settlement deliveries that a queue may resend when acknowledgement is lost.

## How it works

```mermaid
flowchart LR
    accTitle: Microservices Idempotent Consumer example
    N1["Delivered event"]
    N2["Begin transaction"]
    N3["Insert inbox identity"]
    N4["Apply debit and commit"]
    N5["Skip debit"]
    N1 --> N2
    N2 --> N3
    N3 -->|new identity| N4
    N3 -->|already present| N5
```

## In this project

Consuming E1 and redelivering it after reopening SQLite leaves a single 8,000-cent debit.

**Counterexample.** Writing an inbox marker for E2 separately before applying its debit makes the retry skip an effect that never happened.

**Scope.** The test reopens the SQLite database and delivers the same logical event directly to the handler.

[IdempotentConsumerRecordsEffectAndInboxTogether](SettlementTests.cs) · [Ledger.cs](Ledger.cs)

## Tradeoffs

- **Benefit.** At-least-once delivery can be handled without duplicating committed effects.
- **Cost.** Stable identities, atomic writes, marker retention, and deduplication scope have to match the producer and broker contracts.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project. The test creates its own temporary SQLite database.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/microservices-idempotent-consumer/) · [Transactional Outbox](../003-outbox/README.md) · [Microservices Messaging](../086-microservices-messaging/README.md)
