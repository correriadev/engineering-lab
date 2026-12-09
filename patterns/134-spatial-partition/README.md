# Spatial Partition

## Pattern

Spatial Partition divides a space into regions that can be searched independently. Range queries examine every region that overlaps the search area and then check exact distances.

[Robert Nystrom’s Game Programming Patterns](https://github.com/munificent/game-programming-patterns)

## Use case

Use it to find a nearby support location without scanning every point in a large dataset.

## How it works

```mermaid
flowchart LR
    accTitle: Spatial Partition example
    N1["Query point and radius"]
    N2["Find intersecting cells"]
    N3["Collect candidate points"]
    N4["Apply exact distance"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
```

## In this project

Searching near the boundary of a ten-unit cell finds the east point in the adjacent cell.

**Counterexample.** Searching only the query's own cell misses that point despite its proximity.

[Near_point_in_adjacent_cell_is_included](ClosingTests.cs) · [Closing.cs](Closing.cs)

## Tradeoffs

- **Benefit.** Partitioning can reduce the number of points inspected for a local query.
- **Cost.** Cell size affects candidate counts and boundary overhead. Insertions and moves must keep the index consistent.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/spatial-partition/) · [Data Locality](../125-data-locality/README.md) · [Sharding](../147-sharding/README.md)
