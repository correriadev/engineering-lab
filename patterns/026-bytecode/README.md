# Bytecode

## Pattern

Bytecode encodes a program as a sequence of small instructions for a virtual machine. A compiler lowers the source expression into those instructions, and the runtime interprets their operations.

## Use case

Use it to distribute a restricted eligibility language to workers while keeping rule execution inside a defined instruction set.

## How it works

```mermaid
flowchart TD
    accTitle: Bytecode example
    N1["Rule expression"]
    N2["Parse"]
    N3["Compile to instructions"]
    N4["Run against amount"]
    N5["Decision"]
    N6["Unknown instruction"]
    N7["Runtime rejection"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N4 --> N5
    N6 --> N7
```

## In this project

The exercise compiles a positive-amount rule with an 8,000-cent limit and compares its result with the directly evaluated expression. The runtime rejects an unknown instruction.

**Counterexample.** A permissive runtime interprets the unknown instruction as success, allowing a 100,000-cent payment to pass a missing check.

[BytecodeRejectsUnknownOpcode](PolicyTests.cs) · [Policies.cs](Policies.cs)

## Tradeoffs

- **Benefit.** A stable instruction format separates authoring from execution and can be reused across many inputs.
- **Cost.** The compiler and runtime must agree on instruction semantics and versions. Each instruction and invalid encoding needs deliberate validation.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/bytecode/) · [Interpreter](../035-interpreter/README.md) · [Rule Engine](../039-rule-engine/README.md)
