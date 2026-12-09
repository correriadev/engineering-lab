# Leader Election

## Pattern

Leader Election selects one worker to perform a coordinated operation. A lease bounds leadership in time, and a fencing token lets the resource reject stale owners after a handoff.

## Use case

Use it when only one worker should advance a settlement cursor, even if a former leader resumes after a pause.

## How it works

```mermaid
flowchart LR
    accTitle: Leader Election example
    N1["Workers"]
    N2["Elect owner and issue fence"]
    N3["Write cursor with fence"]
    N4{"Fence and lease current?"}
    N5["Accept update"]
    N6["Reject former owner"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N4 -->|yes| N5
    N4 -->|no| N6
```

## In this project

The first lease prevents an early takeover. After expiry a new leader writes cursor 42 while the former leader's write is rejected.

**Counterexample.** Trusting a worker just because it once acquired leadership would let it overwrite the new cursor after its lease expired.

[Former_leader_cannot_overwrite_the_new_cursor](TopologyTests.cs) · [Topology.cs](Topology.cs)

## Tradeoffs

- **Benefit.** Leadership simplifies coordination for resources with one active owner.
- **Cost.** Leases depend on time assumptions, and every relevant write must enforce the current fence. Handoffs can temporarily interrupt progress.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/leader-election/) · [Optimistic Offline Lock](../064-optimistic-offline-lock/README.md) · [Leader-Followers](../102-leader-followers/README.md)
