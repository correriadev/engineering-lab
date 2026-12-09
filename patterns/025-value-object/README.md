# Value Object

## Pattern

A value object represents a concept defined by its attributes. Equality compares those attributes according to domain normalization rules.

[Martin Fowler’s enterprise application patterns catalogue](https://martinfowler.com/eaaCatalog/)

## Use case

Use it for account references whose spelling may vary in case or whitespace while identifying the same account.

## How it works

```mermaid
flowchart TD
    accTitle: Value Object example
    N1["Raw account text"]
    N2["Normalize case and whitespace"]
    N3["AccountRef"]
    N4["Value equality"]
    N5["Single set entry"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N4 --> N5
```

## In this project

The set treats an account label with surrounding whitespace and its uppercase canonical form as a single AccountRef.

**Counterexample.** Two separate objects that use reference equality stay distinct in a set even when both contain the same account label.

[ValueObjectNormalizesAccountIdentity](InitiationTests.cs) · [Initiation.cs](Initiation.cs)

## Tradeoffs

- **Benefit.** Equality and canonical form become consistent across collections, comparisons, and operations.
- **Cost.** Normalization can erase meaningful differences. Changing equality later affects hashes, keys, and persisted representations.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/value-object/) · [Money](../017-money/README.md) · [Immutable](../016-immutable/README.md)
