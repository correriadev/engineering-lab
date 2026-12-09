# Page Controller

## Pattern

Page Controller handles requests for one page or tightly related set of actions. It validates page inputs and invokes the application operation that supplies the result.

[Martin Fowler’s enterprise application patterns catalogue](https://martinfowler.com/eaaCatalog/)

## Use case

Use it for an audit page that should reject blank payment identities before performing a lookup.

## How it works

```mermaid
flowchart LR
    accTitle: Page Controller example
    N1["Audit page request"]
    N2["DivergencePage"]
    N3{"Identity valid?"}
    N4["Delegate audit lookup"]
    N5["Reject before lookup"]
    N1 --> N2
    N2 --> N3
    N3 -->|yes| N4
    N3 -->|no| N5
```

## In this project

DivergencePage rejects a whitespace identity and delegates a valid p1 identity to the audit operation.

**Counterexample.** A copied route constructs an audit path with no identifier when it skips validation.

[Divergence_page_validates_identity_before_delegating](PortalTests.cs) · [Portal.cs](Portal.cs)

## Tradeoffs

- **Benefit.** Page-specific validation and navigation are easy to locate and test.
- **Cost.** Shared policies can be duplicated across page controllers unless common routing and validation have clear owners.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/page-controller/) · [Front Controller](../176-front-controller/README.md) · [Model-View-Controller (MVC)](../180-model-view-controller/README.md)
