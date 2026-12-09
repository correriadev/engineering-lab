# Microservices Aggregator

## Pattern

A microservices aggregator calls several sources and combines their results into one response. Each source's ownership and failure state need a defined place in the combined result.

## Use case

Use it for a support view that retrieves settlement status and an optional delivery notice in one operation.

## How it works

```mermaid
flowchart TD
    accTitle: Microservices Aggregator example
    N1["Support request"]
    N2["Aggregator"]
    N3["Payment status source"]
    N4["Notice source"]
    N5["Result with status and notice availability"]
    N1 --> N2
    N2 --> N3
    N2 --> N4
    N3 --> N5
    N4 -->|unavailable| N5
```

## In this project

The in-process example returns settled from the payment source and a missing value for the failed notice lookup.

**Counterexample.** Using failure of the notice lookup to classify the payment changes a settled status based on an unrelated source.

[Aggregating_a_failed_notice_does_not_reclassify_the_payment](PortalTests.cs) · [Portal.cs](Portal.cs)

## Tradeoffs

- **Benefit.** Clients can make one call for a composed result and let the aggregator handle dependency details.
- **Cost.** Fan-out adds dependence on the slowest required source. Deadlines, partial failures, and source authority need explicit policies.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/microservices-aggregrator/) · [Fan-Out/Fan-In](../115-fanout-fanin/README.md) · [Backends For Frontends](../171-backends-for-frontends/README.md)
