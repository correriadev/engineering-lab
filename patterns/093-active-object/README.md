# Active Object

## Pattern

An Active Object decouples submitting a method call from executing it. A scheduler accepts requests into a queue and executes them under the active object's concurrency rules.

[Pattern-Oriented Software Architecture on concurrency](https://www.dre.vanderbilt.edu/~schmidt/POSA/POSA2/conc-patterns.html)

## Use case

Use it for an account owner that should handle reserve and release commands in mailbox order even when the first command waits.

## How it works

```mermaid
flowchart TD
    accTitle: Active Object example
    N1["Caller commands"]
    N2["Account mailbox"]
    N3["Reserve waits for signal"]
    N4["Apply reserve"]
    N5["Apply release"]
    N6["Direct bypass"]
    N7["Effects outside mailbox order"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N4 --> N5
    N6 --> N7
```

## In this project

The first command waits on a test signal. The mailbox still applies reserve before release, while a direct bypass appears earlier in the recorded effects.

**Counterexample.** Running a caller's operation outside the mailbox sidesteps the ordering guarantee.

[Blocked_command_preserves_mailbox_order_while_bypass_reorders_effects](ConcurrencyTests.cs) · [Concurrency.cs](Concurrency.cs)

## Tradeoffs

- **Benefit.** Callers can submit work concurrently while the owner serializes access to its state.
- **Cost.** A blocked request can delay everything behind it. Mailbox bounds, cancellation, and shutdown behavior need a policy.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/active-object/) · [Actor Model](../094-actor-model/README.md) · [Half-Sync/Half-Async](../101-half-sync-half-async/README.md)
