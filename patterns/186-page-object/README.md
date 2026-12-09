# Page Object

## Pattern

A Page Object models a screen through meaningful operations such as submit or read status. It owns selectors and driver interactions so callers can use the same workflow as the UI changes.

## Use case

Use it for receipt automation that should survive a rename of the submit button or status selector.

## How it works

```mermaid
flowchart LR
    accTitle: Page Object example
    N1["Test workflow"]
    N2["ReceiptPageObject"]
    N3["Submit and read status"]
    N4["Driver with current selectors"]
    N5["Accepted status or driver error"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N4 --> N5
```

## In this project

The same submit and status operations work with two sets of selectors in an in-memory driver. A stale selector propagates a driver failure.

**Counterexample.** A helper that swallows a selector failure reports success even though the payment was never submitted through the driver.

**Scope.** The current driver is a controlled in-memory implementation. Browser timing and DOM behavior belong to a separate browser test.

[Semantic_submit_and_read_work_after_selector_rename](PortalTests.cs) · [Portal.cs](Portal.cs)

## Tradeoffs

- **Benefit.** Tests express user actions while selector and timing details have one owner.
- **Cost.** Large page objects can hide assertions or become difficult to maintain. Real browser behavior still requires a browser-level test when it matters.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/page-object/) · [Arrange/Act/Assert](../149-arrange-act-assert/README.md) · [Page Controller](../185-page-controller/README.md)
