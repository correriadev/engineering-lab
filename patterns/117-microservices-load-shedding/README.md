# Load Shedding

## Pattern

Load Shedding deliberately rejects or drops selected work during overload. The admission policy defines which requests can be refused and at what point the system acknowledges accepted work.

## Use case

Use it for optional receipt exports when the system needs to preserve its ability to process critical payments.

## How it works

```mermaid
flowchart LR
    accTitle: Load Shedding example
    N1["Optional job"]
    N2{"Capacity available?"}
    N3["Admit and acknowledge"]
    N4["Reject before acknowledgement"]
    N5["Retain until consumed"]
    N1 --> N2
    N2 -->|yes| N3
    N2 -->|no| N4
    N3 --> N5
```

## In this project

The full backlog rejects job 2, retains accepted job 1, and accepts job 3 when space becomes available.

**Counterexample.** Dropping the oldest accepted job to admit new work silently removes a request the caller already submitted.

[Shed_new_optional_work_before_acknowledging_it](CapacityTests.cs) · [Capacity.cs](Capacity.cs)

## Tradeoffs

- **Benefit.** Early refusal limits further pressure and gives callers a clear result for an unaccepted request.
- **Cost.** Choosing what to refuse is a service contract. Retries can amplify overload without delay, priorities, and explicit acknowledgement.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/microservices-load-shedding/) · [Backpressure](../112-backpressure/README.md) · [Rate Limiting](../119-rate-limiting-pattern/README.md)
