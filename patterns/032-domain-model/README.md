# Domain Model

## Pattern

A domain model puts business state and behavior together. Domain operations enforce invariants across transitions such as reserve, release, and debit.

[Martin Fowler’s enterprise application patterns catalogue](https://martinfowler.com/eaaCatalog/)

## Use case

Use it for a wallet with several related balance buckets and rules that must hold across many operations.

## How it works

```mermaid
flowchart LR
    accTitle: Domain Model example
    N1["Available funds"]
    N2["Reserve"]
    N3["Held funds"]
    N4["Settle"]
    N5["Debited funds"]
    N6["Release"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N4 --> N5
    N3 --> N6
    N6 --> N1
```

## In this project

The wallet rejects a second release. The final available, held, and debited amounts add up to the 10,000-cent opening balance.

**Counterexample.** Editing loose balance fields independently makes the buckets add up to 12,000 cents, creating value in the model.

[DomainModelProtectsReservationsFromDoubleRelease](PolicyTests.cs) · [Policies.cs](Policies.cs)

## Tradeoffs

- **Benefit.** Business vocabulary and transition rules live in one place and can be tested without HTTP or storage.
- **Cost.** A rich model takes deliberate design and may need mapping at persistence boundaries. It is most valuable when the rules span multiple operations.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/domain-model/) · [Private Class Data](../019-private-class-data/README.md) · [Transaction Script](../044-transaction-script/README.md)
