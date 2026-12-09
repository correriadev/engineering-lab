# Rule Engine

## Pattern

A rule engine evaluates a set of rule definitions against input to produce a decision. Versioning the definitions lets a previous decision be evaluated with the rules that applied at the time.

## Use case

Use it when authorization policies change and reviewers need to explain why the same payment used to pass.

## How it works

```mermaid
flowchart LR
    accTitle: Rule Engine example
    N1["Request and rule version"]
    N2["RuleBook"]
    N3["Rules for that version"]
    N4["Decision with version"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
```

## In this project

RuleBook allows the fixture under version 1, declines it under version 2, and reproduces the original decision when version 1 is evaluated again.

**Counterexample.** Evaluating every historical decision under the current rules makes an earlier authorization appear inconsistent.

[RuleEngineCanExplainPriorVersion](PolicyTests.cs) · [Policies.cs](Policies.cs)

## Tradeoffs

- **Benefit.** Rule selection and evaluation can change separately from the application workflow.
- **Cost.** Rules need ownership, version retention, and tests for overlaps or omissions. Indirect control flow can make complex results harder to explain.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/rule-engine/) · [Interpreter](../035-interpreter/README.md) · [Specification](../041-specification/README.md)
