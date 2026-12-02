# Pix operations and presentation exercises

Modules 06 to 11 contain 101 lessons. Each xUnit method has the official entry name in a `Pattern` trait. The reference variant is in the C# component or standard library; the method reproduces the contrast in the same fixture. Tests can be selected by class or trait in Test Explorer. The project is `tests/Pix.Lessons.Operations.Tests/Pix.Lessons.Operations.Tests.csproj`.

| Module | Exercises | What to observe |
|---|---:|---|
| 06 | 19 | Command order, admission counts, state loss after rebuilding the actor, cancellation and per-thread resources. |
| 07 | 10 | Calls to the failing participant, protected capacity, when a producer can continue and pending work after reopening the spool. |
| 08 | 15 | Total in cents, batch composition, duplication between partitions and consistency of the image published for reading. |
| 09 | 12 | Retry budget, rejection of stale tokens, state expiry and continuity of identity and tracing across components. |
| 10 | 22 | Dependency boundaries, fixture isolation, adapter contracts, mutations outside the state owner and resources released on failure. |
| 11 | 23 | Payment state shown to the payer, in-flight intents, masking, response ordering and commands presentation can trigger. |

## Reading the index

`catalog.json` is an array of objects.

| Field | Meaning |
|---|---|
| `pattern` | Entry name in the roadmap. Matches the xUnit trait. |
| `module` | Integer module number. |
| `testClass`, `testMethod` | Fully qualified class and xUnit method. Theory rows point to the same method. |
| `implementation`, `testFile` | Paths from the repository root. The defective variant is near assertions in the test file. |
| `source`, `capability`, `modality`, `scenario`, `counterexample` | Entry address, module title and original study proposal. The limits below qualify the part actually exercised. |
| `test` | Full class.method identifier for report integration. |
| `scope`, `limits` | Boundary actually exercised and limits on interpreting the lesson. |

The network participant, broker, database and browser portal need their own suites to prove deployment properties. Here reproducibility comes from tasks suspended by signals, controlled time sources, and small actors and buffers. The journal and spool use real temporary directories. Cost experiments maintain a known reference result. Proof of throughput, p95 or allocation improvements requires a dedicated load test.

For example, **MapReduce** has two R$80 Pix payments with different identities, an R$20 return and a redelivery of the first Pix. The expected total is R$140. The reduction that groups by identity before deduplication returns that total. The counterexample deduplicates within each input block and counts R$220 when the two deliveries land in different blocks.

## Bulkhead load profile

The same xUnit case `Exports_cannot_take_payment_capacity` runs two topologies of an in-process service. Both have two workers and six queue slots. One divides the budget into two queues with one worker and three slots each. The other serves all requests in one queue with two workers. Each run receives five exports and eight fast payment queries.

A barrier holds exports during the burst. The proof requires one query to complete within that window in the isolated configuration and queries to be pending and rejected in the shared configuration. After releasing the barrier, all admitted work must complete. The method records two JSON lines in xUnit output with the state during saturation and after draining. Each operation reports arrivals, accepts, rejections, pending, running, completions, failures, current and maximum backlog. Queue wait and end-to-end p95 use a monotonic clock and nearest-rank rule; end-to-end latencies consider completed requests only. The test has no performance time limit for passing.
