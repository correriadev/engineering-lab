# Engineering Lab

Engineering Lab is a field guide to design and architecture patterns. The examples use instant payments to study initiation, receipts, and settlement. Each numbered project explains the pattern, shows the flow, and compares the reference behavior with a counterexample.

## Start here

| Example | What to observe |
|---|---|
| [001 Builder](patterns/001-builder/README.md) | Reusing a receipt builder leaves the first receipt's notes independent. |
| [002 Facade](patterns/002-facade/README.md) | One lookup reports settlement and whether a receipt is available. |
| [003 Transactional Outbox](patterns/003-outbox/README.md) | A committed message can be read after reopening the SQLite connection. |
| [004 Sidecar](patterns/004-sidecar/README.md) | A workload keeps making progress while its collector restarts. |

## How to study a pattern

1. Open the pattern's README to find the problem it solves, the Mermaid diagram, and the use case.
2. Run the project's test and read the linked assertions alongside the implementation. The counterexample shows what can go wrong when a key assumption is dropped.
3. Review the tradeoffs and follow the related pattern links to another lesson.

Each of the 192 C# projects runs with the .NET 10 SDK. From the repository root, try Builder.

```sh
cd patterns/001-builder
dotnet test
```

Run Sidecar with Python 3 from its folder using `python3 -m unittest -v`. Its README also covers the optional Kubernetes example. The project folders are self-contained. Copy one elsewhere and run it with the prerequisites listed in that folder.

## Repository map

```mermaid
flowchart LR
    guide["Engineering Lab"] --> projects["Numbered pattern projects"]
    guide --> site["Study site"]
    projects --> example["Local example and tests"]
    site --> browse["Catalogue, simulations and quiz"]
```

Find every project in [patterns](patterns/). Browse interactive comparisons and take the quiz with the [study site](study-site/README.md).
