# Extension Objects

## Pattern

Extension Objects let a base object expose optional capabilities through separately discoverable interfaces. Callers check for a capability before using it.

## Use case

Use it when some payment adapters support receipt lookup and others only initiate a payment.

## How it works

```mermaid
flowchart LR
    accTitle: Extension Objects example
    N1["Client"]
    N2{"Find receipt lookup?"}
    N3["Query receipt"]
    N4["Feature unavailable"]
    N1 --> N2
    N2 -->|registered| N3
    N2 -->|absent| N4
```

## In this project

An empty Extensions object does not advertise IReceiptLookup. A registered implementation returns the receipt for P1 through the same capability query.

**Counterexample.** An object that implements lookup and throws on every call advertises an operation it cannot perform.

[ExtensionObjectsAdvertiseOptionalLookup](InitiationTests.cs) · [Initiation.cs](Initiation.cs)

## Tradeoffs

- **Benefit.** Optional interfaces can evolve independently while the base contract remains small.
- **Cost.** Capability discovery happens at runtime. Callers need a defined response when an extension is absent or incompatible.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/extension-objects/) · [Separated Interface](../053-separated-interface/README.md) · [Acyclic Visitor](../122-acyclic-visitor/README.md)
