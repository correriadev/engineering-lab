# Role Object

## Pattern

Role Object attaches context-specific behavior to a shared core object. Different roles can refer to the same identity while exposing different responsibilities.

## Use case

Use it when a payment institution can act as payer in one transfer and receiver in another.

## How it works

```mermaid
flowchart LR
    accTitle: Role Object example
    N1["Payer role"]
    N2["Participant identity"]
    N3["Receiver role"]
    N1 --> N2
    N3 --> N2
```

## In this project

The payer and receiver roles refer to the same Participant instance. The test preserves the participant's identity across roles.

**Counterexample.** Creating a second participant registration for the receiver role yields a different identifier and splits records that should belong together.

[RoleObjectPreservesParticipantIdentity](InitiationTests.cs) · [Initiation.cs](Initiation.cs)

## Tradeoffs

- **Benefit.** Role-specific behavior can evolve without duplicating identity or requiring a subclass for each combination of roles.
- **Cost.** Role lifetimes, permissions, and access to the shared object need clear boundaries to avoid inconsistent views.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/role-object/) · [Twin](../170-twin/README.md) · [Delegation](../151-delegation/README.md)
