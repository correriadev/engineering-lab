# Model-View-Controller (MVC)

## Pattern

Model-View-Controller separates request handling, application or domain data, and presentation. The controller obtains the model and chooses a view that renders it.

[Martin Fowler’s enterprise application patterns catalogue](https://martinfowler.com/eaaCatalog/)

## Use case

Use it for several receipt formats that should report the same authoritative payment status.

## How it works

```mermaid
flowchart LR
    accTitle: Model-View-Controller (MVC) example
    N1["Receipt request"]
    N2["Controller"]
    N3["Payment model"]
    N4["Select formatter"]
    N5["Selected view"]
    N6["Rendered receipt"]
    N1 --> N2
    N2 --> N3
    N2 --> N4
    N4 --> N5
    N3 --> N5
    N5 --> N6
```

## In this project

ReceiptController renders an Accepted payment with two different formatters. Both formats preserve the model's Accepted status.

**Counterexample.** A formatter that infers settlement from a positive amount displays Settled for the same model.

[Both_receipt_formats_preserve_controller_model_status](PortalTests.cs) · [Portal.cs](Portal.cs)

## Tradeoffs

- **Benefit.** Views can change presentation independently of how the controller obtains data.
- **Cost.** The separation weakens when controllers accumulate business rules or views invent domain state. Keep the model contract intentional.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/model-view-controller/) · [Model-View-Presenter (MVP)](../182-model-view-presenter/README.md) · [Page Controller](../185-page-controller/README.md)
