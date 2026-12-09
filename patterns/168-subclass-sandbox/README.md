# Subclass Sandbox

## Pattern

Subclass Sandbox gives a subclass an extension point and a bounded set of operations supplied by the base class. The available operations constrain how a variant can interact with the application.

[Robert Nystrom’s Game Programming Patterns](https://github.com/munificent/game-programming-patterns)

## Use case

Use it for simulated partner behavior that can emit settlement outcomes through an interface while the PSP ledger remains outside that extension boundary.

## How it works

```mermaid
flowchart LR
    accTitle: Subclass Sandbox example
    N1["Partner request"]
    N2["Base processing hook"]
    N3["Threshold behavior"]
    N4["Emit allowed outcome"]
    N5["Recorded response"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N4 --> N5
```

## In this project

ThresholdBehavior settles 8,000 cents and rejects 8,001, while the separate wallet retains its 10,000 cents.

**Counterexample.** Giving the extension direct access to the wallet lets its code reserve funds and reduce the PSP balance.

**Scope.** The boundary is the operations the base class exposes to a cooperating subclass within one process.

[Simulated_partner_can_emit_outcomes_without_access_to_psp_ledger](CompositionTests.cs) · [Composition.cs](Composition.cs)

## Tradeoffs

- **Benefit.** The base class defines safe capabilities while subclasses customize the intended behavior.
- **Cost.** Inheritance ties variants to the base contract. This interface boundary is not a process security sandbox for arbitrary code.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/subclass-sandbox/) · [Template Method](../043-template-method/README.md) · [Delegation](../151-delegation/README.md)
