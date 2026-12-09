# Transaction Script

## Pattern

Transaction Script organizes the business logic for one request in a procedure. The script reads relevant state, checks invariants, and applies the operation within a transaction or equivalent local boundary.

[Martin Fowler’s enterprise application patterns catalogue](https://martinfowler.com/eaaCatalog/)

## Use case

Use it for a small payments workflow whose reservation and partial return rules are straightforward to express as procedures.

## How it works

```mermaid
flowchart LR
    accTitle: Transaction Script example
    N1["Operation and identifiers"]
    N2["Read balances and payment"]
    N3["Check operation rules"]
    N4["Update within local lock"]
    N5["Keep prior balances"]
    N1 --> N2
    N2 --> N3
    N3 -->|valid| N4
    N3 -->|invalid| N5
```

## In this project

The in-memory script reserves 8,000 cents, rejects a second 3,000-cent reservation, and prevents repeated or excessive returns on a settled payment.

**Counterexample.** A legacy return script permits two returns totaling 10,000 cents against an 8,000-cent payment when it checks each return in isolation.

[TransactionScriptCannotReserveTwiceAgainstTheSameFunds](PolicyTests.cs) · [Policies.cs](Policies.cs)

## Tradeoffs

- **Benefit.** The workflow and its data access are easy to trace for a small number of operations.
- **Cost.** Separate scripts can duplicate rules as the domain grows. A local lock only serializes this process, so shared storage needs its own atomicity guarantees.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/transaction-script/) · [Domain Model](../032-domain-model/README.md) · [Unit of Work](../071-unit-of-work/README.md)
