# Template View

## Pattern

Template View combines a markup structure with a data model to produce a rendered response. The template controls display and formatting while the model retains typed values.

[Martin Fowler’s enterprise application patterns catalogue](https://martinfowler.com/eaaCatalog/)

## Use case

Use it for receipts whose BRL representation must follow Brazilian conventions while accounting remains in integer cents.

## How it works

```mermaid
flowchart LR
    accTitle: Template View example
    N1["Payment model with integer cents"]
    N2["Receipt template"]
    N3["Brazilian currency format"]
    N4["HTML-safe receipt text"]
    N1 --> N2
    N3 --> N2
    N2 --> N4
```

## In this project

The receipt renderer formats one cent as 0,01 and 123,456,789 cents with a numeric display of 1.234.567,89. Rendering preserves the original cents.

**Counterexample.** Parsing formatted currency text as an invariant integer cannot reliably recover the original monetary value.

**Scope.** The example uses a fixed formatted string with HTML encoding and the pt-BR locale.

[Receipt_template_handles_brazilian_cents_without_reading_rendered_money](PortalTests.cs) · [Portal.cs](Portal.cs)

## Tradeoffs

- **Benefit.** Markup and localization can change without changing the payment data model.
- **Cost.** Templates need escaping, conventions for formatting, and clear limits on embedded logic. Reusing display strings for computation creates fragile dependencies.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/templateview/) · [Composite View](../174-composite-view/README.md) · [View Helper](../193-view-helper/README.md)
