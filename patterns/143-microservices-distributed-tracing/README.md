# Microservices Distributed Tracing

## Pattern

Distributed tracing carries context across service boundaries so related spans can be assembled into one trace. Each execution attempt gets a span that preserves its relationship to the originating operation.

[W3C Trace Context](https://www.w3.org/TR/2021/REC-trace-context-1-20211123/)

## Use case

Use it to understand a publication and its repeated delivery attempts across payment services.

## How it works

```mermaid
flowchart LR
    accTitle: Microservices Distributed Tracing example
    N1["Publish settlement"]
    N2["Publication span and trace context"]
    N3["First delivery span"]
    N4["Retry delivery span"]
    N1 --> N2
    N2 --> N3
    N2 --> N4
```

## In this project

Two consumer activities use the same publication as a parent and share its trace identity while keeping distinct span IDs.

**Counterexample.** Creating each consumer activity with a random parent separates it from the publication's trace.

**Scope.** The fixture uses real W3C-formatted .NET activities and reconstructs parents from a serialized ID.

[Two_broker_deliveries_link_back_to_the_publication](TopologyTests.cs) · [Topology.cs](Topology.cs)

## Tradeoffs

- **Benefit.** A coherent trace preserves cause and timing across boundaries even when one message is attempted several times.
- **Cost.** Context propagation, sampling, storage, and identifier handling need clear rules. A trace can be incomplete when a component drops its context.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/microservices-distributed-tracing/) · [Context Object](../048-context-object/README.md) · [Microservices Log Aggregation](../144-microservices-log-aggregation/README.md)
