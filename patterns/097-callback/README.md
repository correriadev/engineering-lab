# Callback

## Pattern

A callback is a function supplied for another operation to invoke later. It can capture the operation identity needed to handle a delayed result.

## Use case

Use it for a payment lookup whose response can arrive after the user has selected a different payment.

## How it works

```mermaid
flowchart TD
    accTitle: Callback example
    N1["Start lookup for A"]
    N2["Bind callback to A"]
    N3["User selects B"]
    N4["Current UI selection becomes B"]
    N5["Response for A"]
    N6["Bound callback"]
    N7["Update status for A"]
    N1 --> N2
    N3 --> N4
    N5 --> N6
    N6 --> N7
```

## In this project

The bound callback stores the settled response under payment A even though the current selection has moved to B.

**Counterexample.** A callback that reads whatever payment is currently selected could apply A's response to B.

[Response_is_bound_to_the_original_payment_identity](ConcurrencyTests.cs)

## Tradeoffs

- **Benefit.** The completion logic can stay close to the initiating operation and capture the exact request context.
- **Cost.** Captured state and callback lifetime need care. Long callback chains can obscure ordering and error propagation.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/callback/) · [Async Method Invocation](../095-async-method-invocation/README.md) · [Promise](../108-promise/README.md)
