# Throttling

## Pattern

Throttling controls how quickly work can consume a resource. The exercise uses scheduled ticks to pace the release of export jobs.

[Azure Architecture Center’s Throttling pattern](https://learn.microsoft.com/en-us/azure/architecture/patterns/throttling)

## Use case

Use it when batch jobs should progress while leaving opportunities for interactive payment work between releases.

## How it works

```mermaid
flowchart LR
    accTitle: Throttling example
    N1["Export submissions"]
    N2["Pending jobs"]
    N3["Release one per tick"]
    N4["Export 1"]
    N5["Interactive payment query"]
    N6["Export 2"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N4 --> N5
    N5 --> N6
```

## In this project

The pacer releases one export per tick. The recorded sequence is export 1, the payment query, then export 2.

**Counterexample.** Releasing the full batch immediately puts both export operations ahead of the interactive work.

[Export_pacing_keeps_interactive_work_available_between_ticks](CapacityTests.cs) · [Capacity.cs](Capacity.cs)

## Tradeoffs

- **Benefit.** Pacing spreads batch work across time and makes its consumption easier to predict.
- **Cost.** A lower release rate can build a backlog and add export latency. Tune thresholds using the constrained resource and the allowed wait.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/throttling/) · [Backpressure](../112-backpressure/README.md) · [Rate Limiting](../119-rate-limiting-pattern/README.md)
