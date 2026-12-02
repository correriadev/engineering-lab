# Study plan · Engineering Lab Pix

The original roadmap defines the experiments and their acceptance criteria. To find implemented tests, consult the [executable catalogue](catalogue.md). For the latest run, open the commit report in GitHub Actions.

## A Pix PSP as a laboratory

The Engineering Lab sample follows a transfer between two fictional participants. The learner initiates a Pix, loses the response after settlement and must demonstrate what actually happened.

### Why Pix

Investing in stocks would also provide good event and concurrency exercises. Its first flow would require choices among orders, partial executions, positions and quotes. Pix starts with a question that serves as a criterion for the whole architecture: how many times did R$80 leave the account to satisfy that intent? Experience with Pix helps judge test realism.

### Lab contract

| Role | Responsibility |
|---|---|
| Payer PSP | Sample internal API, synthetic accounts, reservation, local ledger, idempotency, status lookup and reconciliation. |
| Settlement counterparty | Simulator with its own storage. Records the effect by external identity and offers confirmation, definitive rejection, lookup and an independent statement. |
| Simulated directory | Resolves a fictional key to destination data when that initiation method is selected. The first journey can also use account data. |
| Study channels | The payer initiates and follows up. The operator investigates pending items and compares the external record with the local ledger. |

### Real and modeled

Brazil's Central Bank operates SPI for settlement between different institutions and states that a settled transaction is irrevocable. The API, intermediate states, reservations and HTTP contracts here are simulator decisions. Examples use only synthetic data.

### What this edition delivers

A migration and validation plan, a matrix by family and a roadmap by capability. Exercises are proposed for implementation. The matrix contains 192 entries and the roadmap gives a specific counterexample for each.

## An R$80 Pix

Account A has R$100 available. Intent P1 sends R$80 to B. In each rehearsal, the learner knows the initial balance and can inspect both sides of the boundary.

### Sequence and proofs

| Stage | What to observe |
|---|---|
| 1 · Local acceptance | POST /pix/payments with a stable idempotency key. A SQL transaction creates the intent, reserves R$80 and writes the outbox item. The proposed contract returns 202 and the query URL. R$20 available. |
| 2 · Send | Relay publishes to the broker. The worker uses a stable external identity. The simulator persists the effect before interrupting the response and retains lookup by identity. |
| 3 · Uncertainty | For the PSP, P1 is in reconciliation. The reservation remains linked to P1. Queries and recovery retain the identity. The external record knows the effect already occurred. |
| 4 · Convergence | The reconciler queries the counterparty and confirms settlement. The local transaction converts the reservation to a final debit. Account A still has R$20 available, zero reservation and one R$80 debit. The external statement contains one corresponding settlement. |
| 5 · Variations | A definitive simulator rejection releases the reservation and restores available funds to R$100. A full or partial post-settlement return is another operation, linked to the original, with its own history. |

### Identity

Distinguish the client's HTTP key, internal paymentId, transfer endToEndId and envelope eventId. The traceId is for observation. A charge with txid can be a later extension. The same transfer can originate multiple legitimate events.

### Control test

With sufficient balance, two distinct intents with the same amount and destination must produce two payments. A technical repeat of the first intent retains a single effect. Reusing the same key with different content causes a conflict in the sample contract.

## One product, three profiles

The reference starts with .NET modules for initiation, balance, ledger and reconciliation. Relay, worker and simulator get separate processes in experiments whose proof requires restart or isolation.

### Reproducible profiles

| Profile | Topology and question |
|---|---|
| Domain | xUnit in the IDE with a controlled clock. Validate transitions, amount, invariants and dependency direction without starting services. |
| Local distributed | Compose or Testcontainers for SQL Server, RabbitMQ and Redis. Start a persistent settlement simulator and an HTTP stub for directory queries. Test failures between processes. |
| Operations | Local kind cluster with API and telemetry collector in the same Pod. Restart the collector, observe interruption scope and count one helper per replica. An outbound Ambassador can be studied in a separate rehearsal. |

### Who owns state?

The PSP owns the ledger and reservations. The counterparty owns the external settlement result. Projection, cache and report are derived. For a lost response, the test queries the simulator's independent statement and the PSP balance. A mock returning the API's own status does not prove reconciliation.

### Replacing ReferenceApi

Characterize HTTP creation, persistence, cache with TTL and external failure in the source sample. Port these capabilities to initiation, receipt reading and directory failure before acceptance. For unavailable lookup, test the agreed error and absence of reservation. For settlement timeout after acceptance, test pending state and reconciliation.

### Retiring the previous sample

Point fixtures, Bruno collection, test discovery and workflows to the Pix host. Remove order routes when each capability has an equivalent test in the new domain. Link old fundamentals to the Pix module and preserve the explanation of each principle and GoF pattern.

## Seven architecture rehearsals

For each failure, run the reference variant and the implementation containing the defect. The educational value comes from what balances, identifiers and statements show after recovery.

### Failure matrix

| Pattern | Induced failure and observed property |
|---|---|
| Outbox | Stop the producer between commit and publication. On restart, the message reaches the broker. With dual writes, there is an accepted payment and no recoverable event. |
| Inbox and redelivery | Crash after consumer commit and before ACK. The broker may deliver twice. The financial effect and consumption marker must be atomic. |
| Saga and reconciliation | Apply the same response interruption in two cases: the partner settled or rejected. Preserve the reservation under uncertainty. Release it only after definitive rejection; convert it to a debit after confirmation. |
| CQRS and Event Sourcing | Pause the projector and demonstrate statement lag. In one variant, rebuild the projection by replay and compare it with the ledger. Replay does not send money again. |
| Bulkhead and backpressure | Saturate exports while Pix requests arrive. Measure accepted payments, p95 and backlog with shared resources and independent limits. |
| Sidecar and Ambassador | Stop the collector and measure the trace gap while the ledger confirms the result. In the outbound proxy profile, check that total attempts respect the global budget. |
| Leadership and fencing | Pause the leader, let the second take over and resume the first. Storage must reject a write with the stale token. |

### Returns and races

After settling R$80, race voluntary returns of R$60 and R$40. Also consider amounts committed by in-flight returns. The settled total cannot exceed R$80. The original payment retains its settlement record.

### Order and evidence

Use barriers, an injectable clock and interruption points in fixtures. For convergence, observe a verifiable condition with a deadline, capturing the last state on expiry.

## From principles to 192 entries

Entries have two indexes. The matrix organizes by family and priority. The roadmap organizes by capability, modality and counterexample. This allows starting from an incident or looking up a pattern by name.

### Fundamentals in the Pix case

| Topic | Change or proof |
|---|---|
| OOP, SRP and encapsulation | Introduce partial returns without allowing a screen to alter the balance. Separate receipt presentation from the financial decision. |
| OCP, LSP, ISP and DIP | Add a participant adapter and run the same acceptance contract for both. Separate query and send. The domain depends on the ports it consumes. |
| Builder, Adapter and State | Reuse a builder and prove independence. Translate an unknown external code without inventing success. Receive delayed confirmation and retain a valid transition. |
| Alternative patterns | Compare a simple transaction with Saga as the boundary moves to another process. Apply Event Sourcing only to a variant whose history will be rebuilt. |
| Patterns distant from the critical path | Use Game Loop in the simulator clock; Spatial Partition in a synthetic service map; Bytecode in a fictional policy evaluator. State the cost and condition that would justify each technique. |

### Study coverage

23 GoF, 38 in the main track, 46 comparative and 85 elective. The roadmap places each entry in one of 11 modules and provides an applicable counterexample. Sidecar, Inbox, dead-letter and redrive, fencing, HTTP idempotency and contract evolution are supplementary exercises.

### Completion record

Record the hypothesis, build reference and defective variants, run the same input and retain the result. For structural changes, compare the diff and affected dependencies. For performance, retain the same result and repeat the measurement. The simple alternative can win.

## Pyramid and external contracts

A suite discovered by Test Explorer covers the core. Higher levels exercise boundaries where defects are observable. The report must let another person explain why the final balance is correct.

### Suites and criteria

| Level | Proposed proof and tools |
|---|---|
| Unit and properties | xUnit tests money in BRL, transitions and reservation rules. Generate sequences of confirmations, rejections, duplicates and returns and compare with a reference model. |
| Component and architecture | Host the API in process, simulate ports and check HTTP contract, DI composition, isolation between variants, reference direction and IDE discovery. |
| Real integration | With real SQL and broker, check outbox and inbox atomicity, concurrent barriers, redelivery and recovery. Redis covers read, TTL and expiry. |
| External contract | Version simulated directory and settlement collections in Bruno. Cover acceptance, repeat with the same identity, lookup, rejection and required fields. Validate provider and consumer against agreed examples; version event envelopes and test them with xUnit. |
| E2E | Through the entry API, initiate, lose a response, follow and reconcile a Pix. Compare financial evidence on both sides. In the visual portal journey, navigate to the receipt. |
| Load and operations | In a dedicated profile, induce saturation, process failure and sidecar failure. Record p95, queue depth, recovery time and effect count. |

### Allure as study material

Group by journey, pattern, variant and level. Attach topology, injected failure, initial and final values, delivered events and consolidated effects. Convert per-request Bruno results into the format accepted by the pinned report version; validate count and a sample failure. Remove sensitive data from attachments.

### Meaningful green

The defective variant's test describes and asserts the expected symptom. The reference has its own tests for the correct property. An unexpected defect fails the pipeline; the report preserves the distinction between an educational demonstration and a regression.

## Milestones and trunk pipeline

Use a short branch per vertical change. The first study-ready version already contains a Pix, a reproducible defect and evidence of both variants.

### Milestones with verifiable output

| Milestone | Acceptance criterion |
|---|---|
| 1 · Replacement | Mapping of the previous sample and suite discovered in the IDE. Local acceptance, reservation, lookup and directory error pass on the Pix host. |
| 2 · First real crash | Outbox, broker and simulator with independent state. Lose the response after settlement and converge to exactly one debit, with a report associated with the commit. |
| 3 · Duplicate input | Submit the same key concurrently and also two legitimate intents identical in amount. Assign the correct payment count to each case. |
| 4 · Domain evolution | Contrast rejection, late confirmation, partial return and concurrent returns. Present corresponding GET and Bruno collection. |
| 5 · Operational evolution | Add CQRS, backlog, bulkhead, concurrent reconciliation and sidecar in reproducible profiles. Report costs and guarantees per scenario. |
| 6 · Catalogue coverage | Use the 192 rows as a backlog. Each lesson points to pattern, counterexample, test and evidence. Count only those implemented and executed. |

### GitHub Actions

Short PRs on main run restore, build, unit, architecture, Bruno contracts, integration and the critical journey. A required check aggregates results and blocks regressions. On push to main, run full coverage and publish Allure associated with the SHA. Schedule more expensive load, kind and extensive replay variations.

### Publication criterion

Preserve test data as an artifact even on failure. Validate that the report job does not turn failure into success. Pin tool and image versions, use synthetic data, expose Allure history by run and document how to reproduce the journey locally.

## Sources and simulation boundaries

Use Central Bank material for payment semantics. Consult each pattern's reference before comparing design alternatives. HTTP contracts described in the plan belong to the lab.

### Central Bank of Brazil

| Document | Source |
|---|---|
| SPI and finality | https://www.bcb.gov.br/estabilidadefinanceira/sistemapagamentosinstantaneos |
| Key directory | https://www.bcb.gov.br/estabilidadefinanceira/dict |
| Return initiated by the recipient | https://www.bcb.gov.br/content/estabilidadefinanceira/pix/Guia%20MED.pdf |

### Patterns and tools

| Reference | Source |
|---|---|
| Pattern catalogue | https://java-design-patterns.com/patterns/ |
| Transactional Outbox | https://microservices.io/patterns/data/transactional-outbox.html |
| Kubernetes sidecar | https://kubernetes.io/docs/concepts/workloads/pods/sidecar-containers/ |
| Bruno in CI | https://docs.usebruno.com/bru-cli/run/options |
| Allure and xUnit | https://allurereport.org/docs/xunit/ |
| Workflow events | https://docs.github.com/en/actions/reference/workflows-and-actions/events-that-trigger-workflows |

### Pix edition materials

[matrix.md](matrix.md) orders entries by family. [study-guide.md](study-guide.md) links each entry to an exercise and counterexample. The target repository for implementation is github.com/correriadev/engineering-lab.
