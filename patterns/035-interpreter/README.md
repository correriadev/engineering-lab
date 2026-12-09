# Interpreter

## Pattern

An interpreter represents a language's syntax as expressions and evaluates those expressions against an input. The parser preserves grouping and precedence before evaluation begins.

## Use case

Use it when a limited rule language needs to express limits and Boolean combinations without deploying a new application build for each rule.

## How it works

```mermaid
flowchart LR
    accTitle: Interpreter example
    N1["Rule text"]
    N2["Parse with precedence"]
    N3["Expression tree"]
    N4["Evaluate against amount"]
    N5["Rule outcome"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N4 --> N5
```

## In this project

At 8,000 cents, the test observes that explicit parentheses change how a rule combining OR and AND evaluates.

**Counterexample.** A left-to-right evaluator ignores the intended precedence and gives the wrong result for the ungrouped expression.

[InterpreterRespectsGrouping](PolicyTests.cs) · [Policies.cs](Policies.cs)

## Tradeoffs

- **Benefit.** A small grammar gives rule authors a controlled vocabulary that can be validated and explained.
- **Cost.** The implementation owns syntax errors, operator precedence, and evaluation limits. Complex languages eventually need dedicated tooling.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/interpreter/) · [Bytecode](../026-bytecode/README.md) · [Rule Engine](../039-rule-engine/README.md)
