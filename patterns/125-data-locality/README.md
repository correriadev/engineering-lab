# Data Locality

## Pattern

Data Locality arranges frequently visited data so nearby processing steps access nearby memory. A contiguous representation can make sequential scans more cache-friendly than following many references.

[Robert Nystrom’s Game Programming Patterns](https://github.com/munificent/game-programming-patterns)

## Use case

Use it for reconciliation totals that scan a large, dense collection of amounts in order.

## How it works

```mermaid
flowchart LR
    accTitle: Data Locality example
    N1["Same sequence of amounts"]
    N2["Contiguous array"]
    N3["Sequential sum"]
    N4["Linked nodes"]
    N5["Follow references and sum"]
    N6["Compare totals"]
    N1 --> N2
    N2 --> N3
    N1 --> N4
    N4 --> N5
    N3 --> N6
    N5 --> N6
```

## In this project

The test compares an array and a linked representation with identical inputs. Both sum to 5,000,050,000.

**Counterexample.** Comparing a scan that omits the final element gives a different result and makes any performance comparison invalid.

**Scope.** The test verifies equivalent work and results for the memory layouts. A separate benchmark is needed to compare speed.

[Contiguous_and_linked_scans_must_consume_identical_inputs](ClosingTests.cs) · [Closing.cs](Closing.cs)

## Tradeoffs

- **Benefit.** A layout that matches access patterns can reduce cache misses and pointer chasing on a hot scan.
- **Cost.** Contiguous layouts can complicate updates or require data copying. The fixture checks equivalent results, and performance needs a separate benchmark.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/data-locality/) · [Object Pool](../106-object-pool/README.md) · [Iterator](../131-iterator/README.md)
