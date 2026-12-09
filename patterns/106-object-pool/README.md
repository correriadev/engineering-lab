# Object Pool

## Pattern

An object pool keeps expensive or frequently allocated objects available for reuse. Renting transfers temporary ownership, and returning should reset state required by the next renter.

## Use case

Use it for export buffers that repeatedly hold sensitive receipt bytes.

## How it works

```mermaid
flowchart LR
    accTitle: Object Pool example
    N1["Rent export buffer"]
    N2["Write receipt bytes"]
    N3["Return buffer"]
    N4["Clear contents"]
    N5["Available pool"]
    N6["Rent cleaned buffer"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N4 --> N5
    N5 --> N6
```

## In this project

The test rents, writes, returns, and rents the same buffer again. Its first byte has been cleared before reuse.

**Counterexample.** A pool that stores the buffer as-is hands the next renter the previous receipt byte.

[Next_export_cannot_read_previous_receipt_bytes](ConcurrencyTests.cs) · [Concurrency.cs](Concurrency.cs)

## Tradeoffs

- **Benefit.** Reuse can reduce repeated allocation and initialization.
- **Cost.** Resetting state costs work and must cover all sensitive data. Pool sizing, double returns, and use after return need protection.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/object-pool/) · [Thread-Pool Executor](../110-thread-pool-executor/README.md) · [Flyweight](../129-flyweight/README.md)
