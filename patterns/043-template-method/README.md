# Template Method

## Pattern

Template Method defines the order of a workflow in a base operation and leaves specific steps to implementations. Shared checks run for every variation through that workflow.

## Use case

Use it to import records from CSV and pipe-delimited files while applying the same record validation.

## How it works

```mermaid
flowchart LR
    accTitle: Template Method example
    N1["Import rows"]
    N2["Parse using format hook"]
    N3["Validate common rules"]
    N4["Accepted records"]
    N5["Format error"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N3 -->|invalid row| N5
```

## In this project

Both importers produce equivalent records for valid inputs. The pipe importer rejects a row with an empty destination and zero amount.

**Counterexample.** Parsing the pipe fields directly bypasses the validation step and produces a zero-cent record.

[TemplateMethodValidatesEveryImportFormat](PolicyTests.cs) · [Policies.cs](Policies.cs)

## Tradeoffs

- **Benefit.** The ordering and shared invariants remain centralized while each input format supplies its parsing logic.
- **Cost.** The extension points are tied to the base algorithm. A variant that needs a different workflow can strain the hierarchy.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/template-method/) · [Factory Method](../014-factory-method/README.md) · [Pipeline](../133-pipeline/README.md)
