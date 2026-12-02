# From the two codebases to the Pix sample

Engineering Lab brings together the application, infrastructure, study material and suites. The Pix host takes the place of ReferenceApi in this repository. The table maps capabilities from the source codebases to concrete entries in the new sample.

| Source | Pix application and verification |
|---|---|
| Fundamentals · OOP (class and object, state, encapsulation, abstraction, inheritance, composition and polymorphism) | Independent balance instances, behavioral reservation, injected policies and receipt export. [Code](../lessons/Pix.Fundamentals/Reservations.cs) and [suite](../tests/Pix.Fundamentals.Tests/FundamentalsTests.cs) |
| Fundamentals · SOLID | Separate reservation rules, presentation and persistence. Replace the settlement port or its implementation and run the shared contract. The architecture suite checks core dependencies. [Rules](../src/Pix.Domain/Payments.cs), [participant contracts](../tests/Pix.Lessons.Core.Tests/ParticipantTests.cs) and [fundamentals](../tests/Pix.Fundamentals.Tests/FundamentalsTests.cs) |
| Fundamentals · DemoDI | Inject multiple policies, resolve open generics, compare transient/scoped/singleton and detect captive dependencies. [DI suite](../tests/Pix.Fundamentals.Tests/FundamentalsTests.cs) |
| Fundamentals · ProjetoA and ProjetoB | Compile an external consumer of an exporter or reservation. Prove permitted access and compiler diagnostics for private modification, inheritance from a sealed class and members of another assembly. [Compilation proofs](../tests/Pix.Fundamentals.Tests/FundamentalsTests.cs) |
| Fundamentals · DesignPatterns | The 23 GoF patterns include scenarios such as Builder with shared state, policy Strategy and status Adapter. The matrix identifies GoF priority. [Matrix](matrix.md) |
| Boilerplate · API, SQL and cache | Create a Pix and independently observe the ledger. On the first receipt read, require a cache miss, populate Redis, and verify the value and TTL up to 300 s. [Sample suite](../tests/Pix.Sample.Tests/SampleJourneys.cs) |
| Boilerplate · simulated HTTP catalog | Deterministic key directory. Check PSP status 502, correlated call, and absence of payment and reservation when the external lookup fails. [Suite and journal](../tests/Pix.Sample.Tests/SampleJourneys.cs) |
| Boilerplate · test discovery, evidence and execution | xUnit, Playwright suite, real SQL/RabbitMQ tests, Bruno contracts and Allure 3. The pipeline runs the same suites, preserves results and separates runs by commit. [CI](../.github/workflows/pix-lab.yml) |
| Distributed lab | Outbox, Inbox, replay, reconciliation, returns, dead-letter recovery and sidecar. Connect each component proof to the corresponding operational experiment. [Worker](../src/Pix.Worker/README.md) and [execution](../infra/README.md) |

Public Pix rules serve as a domain reference. API routes, programmable failures and fixture bookkeeping belong to the lab simulator. [SPI](https://www.bcb.gov.br/estabilidadefinanceira/sistemapagamentosinstantaneos) · [DICT](https://www.bcb.gov.br/estabilidadefinanceira/dict)
