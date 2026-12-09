# Parameter Object

## Pattern

A parameter object groups the values that describe one operation. Named fields and domain-specific types make the role of each argument visible.

## Use case

Use it for a transfer whose payer, recipient, and amount would otherwise be three easily swapped strings.

## How it works

```mermaid
flowchart LR
    accTitle: Parameter Object example
    N1["Payer"]
    N2["Transfer"]
    N3["Recipient"]
    N4["Money in cents"]
    N5["Debit uses payer identity"]
    N1 --> N2
    N3 --> N2
    N4 --> N2
    N2 --> N5
```

## In this project

Transfer accepts a Payer, a Recipient, and Money. The test checks the payer's account and uses the C# compiler to show that reversed role types are rejected.

**Counterexample.** A legacy call accepts the same-shaped arguments in the wrong order and constructs a debit for B.

**Scope.** Roslyn compiles a caller with the wrong argument types and checks diagnostic CS1503.

[ParameterObjectKeepsTheRolesDistinct](InitiationTests.cs) · [ConsumerCompiler.cs](ConsumerCompiler.cs) · [Initiation.cs](Initiation.cs)

## Tradeoffs

- **Benefit.** A named contract is easier to read and can add validation or optional fields in one place.
- **Cost.** Parameter objects can grow into bags of unrelated data. Introducing one for a tiny, stable signature adds a type to learn.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project. The test uses Roslyn to compile its caller snippets.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/parameter-object/) · [Value Object](../025-value-object/README.md) · [Step Builder](../023-step-builder/README.md)
