# Tolerant Reader

## Pattern

A tolerant reader interprets the parts of a message it needs and permits unrelated additions. It still validates fields required for identity and correct behavior.

## Use case

Use it for a settlement response that may gain new metadata while existing consumers continue to process it.

## How it works

```mermaid
flowchart LR
    accTitle: Tolerant Reader example
    N1["Settlement JSON"]
    N2{"Required identity present?"}
    N3["Read known fields and ignore extras"]
    N4["Reject payload"]
    N1 --> N2
    N2 -->|yes| N3
    N2 -->|no| N4
```

## In this project

SettlementReader accepts a message with an extra field and rejects a message that lacks its end-to-end identity.

**Counterexample.** A loose parse can read a settled status from the incomplete message even though the consumer cannot correlate it to a payment.

[TolerantReaderAcceptsExtrasRequiresIdentity](ParticipantTests.cs) · [ParticipantContracts.cs](ParticipantContracts.cs)

## Tradeoffs

- **Benefit.** Additive producer changes can reach old consumers without requiring a coordinated release.
- **Cost.** Decide which fields are essential and how to detect incompatible semantics. Excessively loose reading can hide a broken contract.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/tolerant-reader/) · [Abstract Document](../005-abstract-document/README.md) · [Microservices Messaging](../086-microservices-messaging/README.md)
