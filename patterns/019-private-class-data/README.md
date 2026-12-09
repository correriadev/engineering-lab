# Private Class Data

## Pattern

Private Class Data keeps mutable state behind operations that enforce the object's rules. External callers can observe results without writing fields directly.

## Use case

Use it for a reservation whose available balance must stay within the opening balance and already-held funds.

## How it works

```mermaid
flowchart LR
    accTitle: Private Class Data example
    N1["Hold request"]
    N2["Reservation.Hold"]
    N3{"Within available balance?"}
    N4["Update private held amount"]
    N5["Read available balance"]
    N6["Reject hold"]
    N1 --> N2
    N2 --> N3
    N3 -->|yes| N4
    N4 --> N5
    N3 -->|no| N6
```

## In this project

The example reserves 80 cents from 100 and rejects a further 21-cent hold, leaving 20 cents available.

**Counterexample.** Writing a negative amount to an exposed field implies an available balance greater than the starting funds.

[PrivateClassDataProtectsReservation](InitiationTests.cs) · [Initiation.cs](Initiation.cs)

## Tradeoffs

- **Benefit.** One owner can enforce invariants on each transition and expose meaningful observations.
- **Cost.** Callers may need explicit queries and serialization boundaries. Access control alone cannot coordinate separate objects or processes.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/private-class-data/) · [Domain Model](../032-domain-model/README.md) · [Monolithic Architecture](../157-monolithic-architecture/README.md)
