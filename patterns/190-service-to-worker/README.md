# Service to Worker

## Pattern

Service to Worker coordinates request handling through a controller, a service or worker that obtains the model, and a view that renders the result. Each part has a distinct responsibility.

[Martin Fowler’s enterprise application patterns catalogue](https://martinfowler.com/eaaCatalog/)

## Use case

Use it for a receipt page that may be refreshed repeatedly while the underlying transfer remains the same.

## How it works

```mermaid
flowchart TD
    accTitle: Service to Worker example
    N1["Receipt request"]
    N2["Dispatcher"]
    N3["Read-only query worker"]
    N4["Payment view model"]
    N5["Render status"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N4 --> N5
```

## In this project

The dispatcher queries the payment twice and renders settled both times.

**Counterexample.** Putting debit behavior in the rendering callback triggers a new effect on each refresh.

[Rendering_again_cannot_reissue_payment](PortalTests.cs) · [Portal.cs](Portal.cs)

## Tradeoffs

- **Benefit.** Handlers, data retrieval, and rendering can be changed and tested independently.
- **Cost.** The dispatch pipeline adds boundaries to maintain. Distinguish action requests from display requests and pass an appropriately narrow model to the view.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/service-to-worker/) · [Front Controller](../176-front-controller/README.md) · [View Helper](../193-view-helper/README.md)
