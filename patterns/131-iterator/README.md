# Iterator

## Pattern

An iterator gives callers sequential access without exposing the collection's traversal mechanics. An iterator over changing data can use a cursor and a watermark to define which items are in scope.

## Use case

Use it for statement pagination while new records may arrive between page requests.

## How it works

```mermaid
flowchart LR
    accTitle: Iterator example
    N1["Begin read"]
    N2["Capture upper ID watermark"]
    N3["Read IDs above cursor"]
    N4["Emit next page"]
    N5["Advance cursor"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N4 --> N5
    N5 --> N3
```

## In this project

The iterator returns [2, 3] followed by [4], despite insertion of ID 1 and addition of ID 5 between reads.

**Counterexample.** Offset paging on the modified list returns [3, 4] for the next page and repeats ID 3.

[Watermark_and_cursor_preserve_page_membership_after_insert](ClosingTests.cs) · [Closing.cs](Closing.cs)

## Tradeoffs

- **Benefit.** Traversal state has one owner, and a stable ordering key can reduce the effects of concurrent inserts.
- **Cost.** A watermark provides only the guarantees defined by the ordering and mutation rules. Updates, deletes, and consistent snapshots need separate consideration.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/iterator/) · [Filterer](../033-filterer/README.md) · [Version Number](../072-version-number/README.md)
