# Leader-Followers

## Pattern

Leader-Followers rotates which worker waits for the next event. After accepting work, the leader lets a follower take over intake while it processes its own event.

[Pattern-Oriented Software Architecture on concurrency](https://www.dre.vanderbilt.edu/~schmidt/POSA/POSA2/conc-patterns.html)

## Use case

Use it when several workers can handle independent requests and a slow handler should leave another worker free to accept work.

## How it works

```mermaid
flowchart LR
    accTitle: Leader-Followers example
    N1["Current leader"]
    N2["Accept next job"]
    N3["Release leadership"]
    N4["Process accepted job"]
    N5["Follower becomes leader"]
    N1 --> N2
    N2 --> N3
    N3 --> N4
    N3 --> N5
    N5 --> N2
```

## In this project

The first job waits on a test signal. A second call to ServeNext can accept and complete another job while that signal is still blocked.

**Counterexample.** Holding the intake lock for the full processing duration prevents another worker from accepting new work.

[Next_follower_can_accept_while_previous_leader_processes](ConcurrencyTests.cs) · [Concurrency.cs](Concurrency.cs)

## Tradeoffs

- **Benefit.** Workers can rotate shared intake duties without a separate permanent dispatcher thread.
- **Cost.** Leadership handoff and shutdown require coordination. Parallel processing after handoff may complete events out of order.

## Run

From this folder, use the .NET 10 SDK. The first run restores the dependencies declared in the project.

```sh
dotnet test
```

## Further reading

[Catalogue pattern reference](https://java-design-patterns.com/patterns/leader-followers/) · [Reactor](../109-reactor/README.md) · [Thread-Pool Executor](../110-thread-pool-executor/README.md)
