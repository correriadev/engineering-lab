# Bridge

## Pattern

Bridge lets two dimensions of an abstraction vary independently by connecting them through composition. A high-level operation delegates the implementation of one dimension to a separate object.

## Use case

Use it when a receipt format and a delivery channel evolve on different schedules, such as adding an audit format to app and email delivery.

## How it works

```mermaid
flowchart LR
    accTitle: Bridge example
    N1["ReceiptDelivery"]
    N2["Format strategy"]
    N3["Formatted receipt"]
    N4["Send callback"]
    N5["App or email"]
    N1 --> N2
    N2 --> N3
    N1 --> N4
    N3 --> N4
    N4 --> N5
```

## In this project

ReceiptDelivery applies one format and sends its result through a supplied channel. The app and email callbacks both receive the same formatted transfer.

**Counterexample.** The coupled example selects every channel-format pair in one switch. One valid combination is missing and throws.

[BridgeAddsFormatAcrossTwoChannels](InitiationTests.cs) · [Initiation.cs](Initiation.cs)

## Tradeoffs

- **Benefit.** A format can be reused across channels while each dimension evolves independently.
- **Cost.** The two sides need a shared contract. Channels with different capabilities may need rules for supported combinations.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/bridge/) · [Adapter](../045-adapter/README.md) · [Decorator](../031-decorator/README.md)
