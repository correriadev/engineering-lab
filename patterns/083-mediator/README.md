# Mediator

## Pattern

A mediator routes interactions between components so they can depend on a common coordinator rather than calling one another directly. Business rules still belong to the relevant owners.

## Use case

Use it for payment commands and queries that need a common dispatch point while a wallet retains ownership of reservations.

## How it works

```mermaid
flowchart LR
    accTitle: Mediator example
    N1["Reserve request"]
    N2["InstantPaymentMediator"]
    N3["Wallet reservation"]
    N4["Balance query"]
    N5["Wallet available balance"]
    N1 --> N2
    N2 --> N3
    N4 --> N2
    N2 --> N5
```

## In this project

`InstantPaymentMediator` routes a reservation command and balance query to the wallet. The second reservation is rejected by the wallet's funds rule.

**Counterexample.** Giving the mediator its own available balance creates a second state that can diverge from the wallet.

[MediatorRoutesMoneyRulesToWallet](SettlementTests.cs) · [Policies.cs](Policies.cs) · [Settlement.cs](Settlement.cs)

## Tradeoffs

- **Benefit.** Request routing changes in one place without coupling handlers to one another.
- **Cost.** A mediator can become a central dependency or duplicate domain decisions if its coordination boundary is unclear.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/mediator/) · [Chain of Responsibility](../027-chain-of-responsibility/README.md) · [Event Aggregator](../078-event-aggregator/README.md)
