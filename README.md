# Engineering Lab · Pix

A .NET architecture and testing lab. An account with R$100 sends R$80 by Pix. The simulated participant settles the payment, but its response is lost. The client repeats the request. How can we demonstrate how many times the money left the account?

The PSP records the intent and reservation in SQL Server. A worker publishes the outbox to RabbitMQ and delivers the instruction with a stable identity. The counterparty records settlement in its own SQLite database. After recovery, the suite checks both sources and requires **one R$80 debit, one settlement, R$20 available and no reservation**. This project's API, synthetic identifiers and HTTP directory are designed for study.

## Getting started

1. Open [engineering-lab.sln](engineering-lab.sln) in an IDE with .NET 10. Run the fundamentals and lessons projects in Test Explorer. Filter by method name from the [executable index](docs/catalogue.md).
2. Start the local profile for suites that exercise SQL Server, Redis, RabbitMQ and the external participant. The same guide covers Chromium installation and report generation. [Environment and execution](infra/README.md)
3. Open the [PSP portal](http://localhost:5100) to initiate a payment or retrieve a receipt. The [PixJourneys](tests/Pix.E2E.Tests/PixJourneys.cs) suite reproduces lost responses and other failures with isolated synthetic accounts.
4. Open the collection in Bruno and select the **Local** environment to explore the running contract. [Collection and event examples](contracts/README.md)
5. In GitHub Actions, open the PR run and download the `pix-report-…` artifact. Extract it and serve the `allure-report` folder over local HTTP. The report retains each test result and available financial evidence. [Pipeline](.github/workflows/pix-lab.yml)

The [study plan](docs/plan.md) maps milestones to acceptance criteria.

### Visual Studio on Windows

With .NET 10 and Docker Desktop in Linux mode, copy `.env.example` to `.env` and set the local credentials. For SQL Server, use a strong password compatible with the image's policy. Start the infrastructure with `docker compose up -d --build`. Copy `pix.runsettings.example` to `pix.local.runsettings` and enter the same values. Under **Test → Configure Run Settings → Select Solution Wide runsettings File**, select the local copy. Run the suite or an individual method in **Test Explorer**. For the browser journey, use the Chromium installer in the infrastructure guide after building in Release. [Example configuration](pix.runsettings.example)

## What to study

| Question | Starting point |
|---|---|
| How do I navigate the 192 patterns and their counterexamples? | [Index by name with code and test](docs/catalogue.md), [11-module roadmap](docs/study-guide.md), and [matrix by family](docs/matrix.md) |
| How do the old OOP, SOLID, DI and access modifier exercises appear in Pix? | [Migration from the two repositories](docs/migration.md) |
| Why can redelivering a message be correct? | [Relay and consumer](src/Pix.Worker), [PSP transactions](src/Pix.Psp/Sql), and [distributed tests](tests/Pix.Integration.Tests) |
| How can a settled payment be distinguished from a request still awaiting a response? | [Reconciliation tests](tests/Pix.E2E.Tests), [independent simulator](src/Pix.Participant), and [execution profile](infra/README.md) |
| What does the cache actually preserve? | [Receipt test querying HTTP, SQL and Redis](tests/Pix.Sample.Tests/SampleJourneys.cs) |
| What happens when the sidecar restarts? | [Local Kubernetes experiment](infra/kind) |
| How is a class visible across assemblies, and what does the compiler reject? | [Test-compiled consumers and DI lifetimes](tests/Pix.Fundamentals.Tests/FundamentalsTests.cs) |

## Transfer path

```mermaid
flowchart TD
  A["PSP API"] -->|"reservation, payment and outbox"| D["PSP SQL Server"]
  D -->|"relay"| Q["RabbitMQ"]
  Q --> W["Worker and reconciler"]
  W -->|"send or query by endToEndId"| P["Simulated participant"]
  P --> E["External SQLite statement"]
  W -->|"result and ledger entry"| D
  A -->|"settled receipt"| C["Redis with TTL"]
```

## Boundaries

The lab maintains three identities with distinct roles. The idempotency key identifies a client intent within an operation. `endToEndId` identifies the financial instruction at the counterparty. `eventId` identifies a message. The trace identifier is for observability. A return is a new instruction referencing the original settlement. HTTP channels and accounts are fictional and use synthetic data.

The PSP API and worker share local transaction storage. The counterparty keeps its own statement. Redis stores a completed settlement receipt with a five-minute TTL. The simulated directory resolves a key when that initiation mode is chosen. Balance queries use the write model; the projected statement may lag.

Class and component lessons can intentionally reproduce a defect. Tests assert the observed difference between implementations. Proofs requiring real redelivery, persistence across restarts, or Pod lifecycle have their own suites and infrastructure.

Pipeline architecture and exercises are in the [CI and continuous delivery guide](docs/pipeline.md).
