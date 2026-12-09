# Null Object

## Pattern

A Null Object implements an interface with a deliberate neutral behavior. It lets a caller invoke an optional collaborator even when no active implementation is configured.

## Use case

Use it for optional transaction notices where a no-op notification leaves financial state exactly as it was.

## How it works

```mermaid
flowchart LR
    accTitle: Null Object example
    N1["Reserved payment"]
    N2["Optional notice interface"]
    N3["Configured sender"]
    N4["NoNotice"]
    N5["Hold remains reserved"]
    N1 --> N2
    N2 --> N3
    N2 --> N4
    N4 --> N5
```

## In this project

Calling NoNotice after a reservation leaves all 8,000 cents held.

**Counterexample.** Substituting a confirmed settlement for a missing partner response moves the hold into debited funds without evidence.

[NullObjectIsSafeForOptionalNoticeOnly](PolicyTests.cs) · [Policies.cs](Policies.cs)

## Tradeoffs

- **Benefit.** The optional path uses the same call contract and avoids separate null handling at each caller.
- **Cost.** The neutral action must be safe for that specific responsibility. Silent placeholders can hide missing capabilities or substitute a decision that requires evidence.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/null-object/) · [Special Case](../040-special-case/README.md) · [Fallback](../114-fallback/README.md)
