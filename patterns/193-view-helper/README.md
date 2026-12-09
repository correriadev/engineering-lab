# View Helper

## Pattern

A View Helper performs a reusable presentation transformation outside the view template. It can format or adapt domain values while keeping their underlying meaning intact.

[Martin Fowler’s enterprise application patterns catalogue](https://martinfowler.com/eaaCatalog/)

## Use case

Use it to display timestamps at a chosen offset and render BRL currency in a receipt or tracking view.

## How it works

```mermaid
flowchart TD
    accTitle: View Helper example
    N1["Stored timestamp"]
    N2["Time formatting helper"]
    N3["Local display time"]
    N4["Integer cents"]
    N5["Currency formatting helper"]
    N6["BRL display text"]
    N7["Authoritative payment status"]
    N8["View displays status"]
    N1 --> N2
    N2 --> N3
    N4 --> N5
    N5 --> N6
    N7 --> N8
```

## In this project

ReceiptFormat displays 12:30 UTC as 09:30 at an offset of minus three hours. It formats 8,000 cents as Brazilian currency while the payment remains Accepted.

**Counterexample.** A helper that returns Settled for an Accepted record misrepresents the authoritative status, even if it only changes a copy.

[Formatting_changes_neither_instant_nor_financial_state](PortalTests.cs) · [Portal.cs](Portal.cs)

## Tradeoffs

- **Benefit.** Formatting and encoding rules can be reused and tested independently of a complete view.
- **Cost.** A helper can become a second business layer if it makes decisions about settlement or authorization. Keep its contract centered on presentation.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/view-helper/) · [Servant](../164-servant/README.md) · [Template View](../192-templateview/README.md)
