# Service Stub

## Pattern

A service stub provides controlled responses to simulate a dependency. A test can choose data and failure behavior that would be difficult to reproduce reliably against a live service.

## Use case

Use it to exercise partner timeouts and wire-format variations without a live payment provider.

## How it works

```mermaid
flowchart LR
    accTitle: Service Stub example
    N1["Test response queue"]
    N2["WireStatusPort"]
    N3["Timeout or parsed status"]
    N4["Independent payload fixture"]
    N5["SettlementReader"]
    N6["Contract check"]
    N1 --> N2
    N2 --> N3
    N4 --> N5
    N5 --> N6
```

## In this project

The stub first throws a timeout and then returns a rejected result through the wire adapter. The reader also rejects an independently supplied malformed payload.

**Counterexample.** A stub and parser built from the same assumptions can agree on a payload the real partner would reject.

[ServiceStubFacesIndependentWireExamples](ParticipantTests.cs) · [ParticipantContracts.cs](ParticipantContracts.cs)

## Tradeoffs

- **Benefit.** Deterministic responses make failure-path tests fast and repeatable.
- **Cost.** A stub can drift from the actual contract. Independent examples or service contract checks are needed for stronger interoperability evidence.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/service-stub/) · [Tolerant Reader](../055-tolerant-reader/README.md) · [Dependency Injection](../152-dependency-injection/README.md)
