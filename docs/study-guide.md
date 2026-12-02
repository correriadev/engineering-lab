# Engineering Lab Pix — study guide

The lab follows a fictional paying PSP, a simulated counterparty, and a reconciliation statement. Each row below describes a pair of implementations in C# and links to the original entry. The 192 catalog entries are distributed across 11 areas. The case study, counterexamples, and priorities are choices made for this lab. [Java Design Patterns catalog](https://java-design-patterns.com/patterns/)

**How to run a lesson.** Write the same fixture for the reference implementation and the counterexample. First check their common behavior. Then trigger the change or failure and observe a specific property. The counterexample test passes when it demonstrates the expected defect. For extensibility, attach the diff for the same change. For performance, use the same workload and compare correct results before measuring time.

**Modes.** “Reference candidate” identifies a use in the sample or its test suite when the need arises. “Use-case variant” compares two implementations at the same boundary. “Isolated experiment” uses its own fixture, including for algorithms or presentations that do not naturally fit the main journey. “Directed contrast” explores conditions in which a pattern has a particular cost.

**Organization.** The API, workers, and simulator form one study product. Variants live under `lessons/<capability>/<pattern>/`. The xUnit suite is discoverable in the IDE and CI. Allure supports navigation by capability, pattern, and variant. The companion matrix organizes the same entries by family and priority.

## Modules

| Module | Entries |
| --- | --- |
| 01 · Initiation and receipt | 22 |
| 02 · Balance, limits, and validation | 19 |
| 03 · Simulated participant and directory | 13 |
| 04 · Ledger, reservation, and persistence | 17 |
| 05 · Settlement, events, and reconciliation | 20 |
| 06 · Concurrency and statement processing | 19 |
| 07 · Capacity and slow dependencies | 10 |
| 08 · Closing and in-memory simulation | 15 |
| 09 · Operations and topology | 12 |
| 10 · Principles and composition in C# | 22 |
| 11 · Payer and reconciliation portal | 23 |

## 01 · Initiation and receipt

Build two intents by key or account, each with its own amount and identity. Optional receipt fields can evolve.

**Module proof.** Reuse a source, change the second Pix, and compare the first field by field. Test monetary values at boundaries and compile examples with mandatory steps.

| Pattern and source | Mode | Pix experiment | Counterexample to build |
| --- | --- | --- | --- |
| [Abstract Document](https://java-design-patterns.com/patterns/abstract-document/) | Isolated experiment | Add optional metadata to a receipt and read an older version. | Store the main amount in an untyped property. |
| [Abstract Factory](https://java-design-patterns.com/patterns/abstract-factory/) | Isolated experiment | Build compatible initiator and validator families for key or account details. | Combine a key validator with an account initiator. |
| [Bridge](https://java-design-patterns.com/patterns/bridge/) | Use case variant | Combine receipt formats with delivery channels and add a format. | Create a subclass for each combination. |
| [Builder](https://java-design-patterns.com/patterns/builder/) | Reference candidate | Build two payments with the same builder and change the second. | Share the mutable list of additional data. |
| [Component](https://java-design-patterns.com/patterns/component/) | Isolated experiment | Compose the simulator with replaceable clock, statement, and transport components. | Couple clock advancement to sending money. |
| [Converter](https://java-design-patterns.com/patterns/converter/) | Reference candidate | Round-trip an external amount in cents and an internal amount in reais. | Divide by one hundred twice. |
| [Curiously Recurring Template Pattern (CRTP)](https://java-design-patterns.com/patterns/curiously-recurring-template-pattern/) | Isolated experiment | Type the fluent return of specialized Pix fixture builders and compile the consumer. | Scatter casts after each step. |
| [Extension Objects](https://java-design-patterns.com/patterns/extension-objects/) | Isolated experiment | Offer receipt lookup in adapters that advertise the capability. | Force every adapter to throw on lookup. |
| [Factory](https://java-design-patterns.com/patterns/factory/) | Isolated experiment | Create the recipient type from the initiation mode and reject an unknown mode. | Treat an unknown mode as a valid account. |
| [Factory Kit](https://java-design-patterns.com/patterns/factory-kit/) | Use case variant | Assemble simulator adapter families by profile and validate registration at startup. | Discover a missing adapter after reserving the balance. |
| [Factory Method](https://java-design-patterns.com/patterns/factory-method/) | Isolated experiment | Add a compact receipt creator while retaining existing consumers. | Copy class selection to every channel. |
| [Fluent Interface](https://java-design-patterns.com/patterns/fluent-interface/) | Use case variant | Express a test transfer in fluent C# and check which omissions compile. | Silently fill a missing amount with zero. |
| [Immutable](https://java-design-patterns.com/patterns/immutable/) | Reference candidate | Share an accepted payment snapshot among readers and apply a separate update. | Mutate the same snapshot by reference. |
| [Money](https://java-design-patterns.com/patterns/money/) | Reference candidate | Represent BRL in cents or decimal with explicit scale and test R$ 0.01. | Accumulate debits using binary floating point. |
| [Parameter Object](https://java-design-patterns.com/patterns/parameter-object/) | Reference candidate | Group payer, recipient, and amount into named parameters and test swapped identities. | Pass three interchangeable positional strings. |
| [Private Class Data](https://java-design-patterns.com/patterns/private-class-data/) | Use case variant | Encapsulate the reserved balance and attempt to change it outside domain operations. | Expose a public reservation setter. |
| [Property](https://java-design-patterns.com/patterns/property/) | Isolated experiment | Add an optional receipt property and detect an incorrect name or type. | Use an open dictionary for required financial fields. |
| [Prototype](https://java-design-patterns.com/patterns/prototype/) | Use case variant | Clone a payment fixture for another account and compare internal collections. | Share state between the original and the clone. |
| [Role Object](https://java-design-patterns.com/patterns/role-object/) | Use case variant | Use the same fictional participant as payer in one Pix and recipient in the next. | Create two divergent identities for the same participant. |
| [Step Builder](https://java-design-patterns.com/patterns/step-builder/) | Use case variant | Require source, destination, and amount to build the intent and compile an incomplete consumer. | Allow building the intent before identifying the destination. |
| [Type Object](https://java-design-patterns.com/patterns/type-object/) | Use case variant | Add a channel type to the supported channel registry and validate its attributes. | Represent complex financial behavior with incompatible flags. |
| [Value Object](https://java-design-patterns.com/patterns/value-object/) | Reference candidate | Compare two account references by the same normalized value. | Use reference equality to determine whether destinations match. |

## 02 · Balance, limits, and validation

Reserve R$80 against R$100 available and decide a second request. Treat the limit policy as a fictional, versioned rule.

**Module proof.** Run examples below, above, and exactly at the limit against an independent decision table. Check the rejection reason and final balance.

| Pattern and source | Mode | Pix experiment | Counterexample to build |
| --- | --- | --- | --- |
| [Bytecode](https://java-design-patterns.com/patterns/bytecode/) | Isolated experiment | Compile fictional limit rules into instructions and compare results with a direct interpreter. | Accept an unknown instruction as approval. |
| [Chain of Responsibility](https://java-design-patterns.com/patterns/chain-of-responsibility/) | Reference candidate | Order amount, balance, and limit checks and test exactly at the local limit. | Allow a link to skip a mandatory rule. |
| [Collecting Parameter](https://java-design-patterns.com/patterns/collecting-parameter/) | Use case variant | Collect every inconsistency in a reconciliation file in one pass. | Lose the payment associated with each error. |
| [Combinator](https://java-design-patterns.com/patterns/combinator/) | Use case variant | Combine active account, positive amount, and valid recipient predicates using a truth table. | Replace AND with OR in a nested composition. |
| [Currying](https://java-design-patterns.com/patterns/currying/) | Use case variant | Fix a test profile's limit and reuse the function for several amounts. | Capture the limit in a mutable singleton. |
| [Decorator](https://java-design-patterns.com/patterns/decorator/) | Use case variant | Measure each attempt when wrapping the adapter with telemetry and retry. | Count the logical operation as a single transport attempt. |
| [Domain Model](https://java-design-patterns.com/patterns/domain-model/) | Reference candidate | Model reservation, confirmation, and release with balance invariants. | Allow a setter to turn a reservation into available balance. |
| [Filterer](https://java-design-patterns.com/patterns/filterer/) | Use case variant | Filter discrepancies by date and participant while preserving the original set. | Modify the collection when building the second filter. |
| [Function Composition](https://java-design-patterns.com/patterns/function-composition/) | Use case variant | Compose normalization, parsing, and message validation and test incomplete inputs. | Change the amount when normalizing text. |
| [Interpreter](https://java-design-patterns.com/patterns/interpreter/) | Isolated experiment | Interpret a restricted grammar for fictional limits and test operator precedence. | Evaluate rules left to right while ignoring parentheses. |
| [Monad](https://java-design-patterns.com/patterns/monad/) | Use case variant | Chain destination resolution and amount validation results while preserving the original error. | Convert any failure into a default recipient. |
| [Notification](https://java-design-patterns.com/patterns/notification/) | Reference candidate | Collect input errors in an initiation response without creating a payment. | Stop at the first inconsistency and still reserve funds. |
| [Null Object](https://java-design-patterns.com/patterns/null-object/) | Isolated experiment | Use a neutral notifier when the optional notification channel is disabled. | Use a neutral participant that confirms settlement when unavailable. |
| [Rule Engine](https://java-design-patterns.com/patterns/rule-engine/) | Use case variant | Version a local policy and reprocess the same example with both versions. | Rely on the current policy to explain an old authorization. |
| [Special Case](https://java-design-patterns.com/patterns/special-case/) | Isolated experiment | Model an unknown external outcome and send it to reconciliation. | Treat a missing response as a definitive rejection. |
| [Specification](https://java-design-patterns.com/patterns/specification/) | Reference candidate | Compose reservation eligibility rules and test cents at the limit boundary. | Duplicate divergent conditions between API and worker. |
| [Strategy](https://java-design-patterns.com/patterns/strategy/) | Reference candidate | Replace the local limit decision algorithm while keeping the same input contract. | Scatter algorithm selection among controllers. |
| [Template Method](https://java-design-patterns.com/patterns/template-method/) | Use case variant | Reuse import steps for two external statement formats. | Let a specialization skip batch validation. |
| [Transaction Script](https://java-design-patterns.com/patterns/transaction-script/) | Use case variant | Implement a simple reservation in a transaction and measure the diff when partial refunds are introduced. | Duplicate the balance rule in every script. |

## 03 · Simulated participant and directory

Resolve a destination and send an instruction to the external participant using the lab’s own contract. Translate acceptances, rejections, and inconclusive responses.

**Module proof.** Compare the actual payload against examples pinned in the Bruno collection. An extra optional field must be accepted. A missing identity must prevent financial confirmation.

| Pattern and source | Mode | Pix experiment | Counterexample to build |
| --- | --- | --- | --- |
| [Adapter](https://java-design-patterns.com/patterns/adapter/) | Reference candidate | Translate simulated participant statuses and exercise every mapping. | Map a new code to settled by default. |
| [Anti-Corruption Layer](https://java-design-patterns.com/patterns/anti-corruption-layer/) | Reference candidate | Isolate vocabulary, units, and errors from two simulated providers. | Let partner codes decide domain transitions. |
| [Business Delegate](https://java-design-patterns.com/patterns/business-delegate/) | Isolated experiment | Delegate destination lookup in two channels to the same service and compare responses. | Repeat partner selection in each channel. |
| [Context Object](https://java-design-patterns.com/patterns/context-object/) | Isolated experiment | Propagate correlation and call deadline per request, including two concurrent requests. | Store the current correlation in a global variable. |
| [Data Transfer Object (DTO)](https://java-design-patterns.com/patterns/data-transfer-object/) | Reference candidate | Project only agreed data in the payment lookup response. | Serialize the persistence entity as the response. |
| [Dynamic Proxy](https://java-design-patterns.com/patterns/dynamic-proxy/) | Isolated experiment | Instrument a participant lookup using a dynamic proxy and verify cancellation. | Swallow transport exceptions during interception. |
| [Facade](https://java-design-patterns.com/patterns/facade/) | Reference candidate | Offer a consolidated payment and receipt lookup with explicit partial unavailability. | Fabricate a receipt to hide unavailability. |
| [Gateway](https://java-design-patterns.com/patterns/gateway/) | Reference candidate | Expose submission and lookup by external identity and simulate a lost response after acceptance. | Generate a new payment identity on each attempt. |
| [Proxy](https://java-design-patterns.com/patterns/proxy/) | Use case variant | Control access to the receipt document and count repeated reads. | Cache responses under a key shared by all payments. |
| [Separated Interface](https://java-design-patterns.com/patterns/separated-interface/) | Reference candidate | Define the settlement lookup port in the consumer and connect two implementations. | Import the simulator library into the domain. |
| [Service Stub](https://java-design-patterns.com/patterns/service-stub/) | Reference candidate | Program rejection, delay, and a new optional field with corresponding Bruno cases. | Keep stub and client in the same mistaken interpretation of the contract. |
| [Tolerant Reader](https://java-design-patterns.com/patterns/tolerant-reader/) | Reference candidate | Read an external payload with an extra field and reject a missing required identifier. | Ignore every deserialization error. |
| [Virtual Proxy](https://java-design-patterns.com/patterns/virtual-proxy/) | Isolated experiment | Defer reading the full receipt until an operator opens it. | Load attachments for every statement item when listing the page. |

## 04 · Ledger, reservation, and persistence

Record the intent, reservation, and event; preserve history; and prevent two reservations from spending the same available balance.

**Module proof.** Release a simultaneous barrier with two independent SQL connections, check reservations and ledger in persistent storage, and repeat after restarting the host.

| Pattern and source | Mode | Pix experiment | Counterexample to build |
| --- | --- | --- | --- |
| [Composite Entity](https://java-design-patterns.com/patterns/composite-entity/) | Isolated experiment | Persist a reservation header and items and check consistency after aborting the write. | Save children in separate commits. |
| [DAO Factory](https://java-design-patterns.com/patterns/dao-factory/) | Isolated experiment | Switch the DAO family used by a fixture and verify transactional semantics. | Mix connections from different profiles in one unit of work. |
| [Data Access Object (DAO)](https://java-design-patterns.com/patterns/data-access-object/) | Isolated experiment | Read and write transactions through explicit data access and test query boundaries. | Let the DAO decide whether the payment can settle. |
| [Data Mapper](https://java-design-patterns.com/patterns/data-mapper/) | Reference candidate | Reconstruct a payment from SQL rows and check currency and version. | Lose scale or identity during rehydration. |
| [Identity Map](https://java-design-patterns.com/patterns/identity-map/) | Isolated experiment | Load the same reservation twice in a unit of work and compare references. | Let the map survive across requests. |
| [Lazy Loading](https://java-design-patterns.com/patterns/lazy-loading/) | Isolated experiment | Count queries when opening details for one Pix and when listing one hundred. | Introduce a hidden query per statement row. |
| [Metadata Mapping](https://java-design-patterns.com/patterns/metadata-mapping/) | Isolated experiment | Evolve external identifier mapping while preserving previously stored data. | Break historical reads when renaming a column. |
| [Optimistic Offline Lock](https://java-design-patterns.com/patterns/optimistic-offline-lock/) | Reference candidate | Start two reservations against the same balance and check the version and final amount. | Let both read the available balance and overwrite the first write. |
| [Repository](https://java-design-patterns.com/patterns/repository/) | Reference candidate | Load the aggregate controlling the reservation and save under concurrency. | Expose queries over tables that bypass the balance rule. |
| [Serialized Entity](https://java-design-patterns.com/patterns/serialized-entity/) | Isolated experiment | Persist aggregate snapshots and test reading the previous format. | Couple the CLR name to persisted identity. |
| [Serialized LOB](https://java-design-patterns.com/patterns/serialized-lob/) | Use case variant | Store an external envelope as a serialized document and measure the cost of finding a discrepancy. | Use the blob as the only searchable source of transactions. |
| [Single Table Inheritance](https://java-design-patterns.com/patterns/single-table-inheritance/) | Isolated experiment | Map payments and refunds with a discriminator and test required fields by type. | Accept hybrid records that are impossible in the domain. |
| [Table Inheritance](https://java-design-patterns.com/patterns/table-inheritance/) | Isolated experiment | Map transaction types to related tables and count joins in the statement. | Allow a specialized row without a corresponding base record. |
| [Table Module](https://java-design-patterns.com/patterns/table-module/) | Use case variant | Reconcile a batch through table operations and compare with per-item calculation. | Update rows by date without restricting the participant. |
| [Unit of Work](https://java-design-patterns.com/patterns/unit-of-work/) | Reference candidate | Write reservation, payment, and outbox in the same transaction and abort before commit. | Commit the reservation before persisting the event. |
| [Version Number](https://java-design-patterns.com/patterns/version-number/) | Reference candidate | Apply projection updates v2 and then v1 and check the published version. | Treat the last received message as the newest. |
| [Write-Ahead Log](https://java-design-patterns.com/patterns/write-ahead-log/) | Isolated experiment | In educational storage, interrupt after writing the log and before applying the entry, then recover. | Acknowledge a write before persisting the record needed for replay. |

## 05 · Settlement, events, and reconciliation

Separate acceptance by the PSP, execution at the simulated boundary, and knowledge of the result. The response may be lost after the external effect.

**Module proof.** Capture intent, external statement, ledger, and projection before and after recovery. Count effects by identity and check the amount.

| Pattern and source | Mode | Pix experiment | Counterexample to build |
| --- | --- | --- | --- |
| [Command](https://java-design-patterns.com/patterns/command/) | Reference candidate | Record an initiation command with immutable data and repeat the same intent. | Generate another logical identifier when requeuing. |
| [Command Query Responsibility Segregation (CQRS)](https://java-design-patterns.com/patterns/command-query-responsibility-segregation/) | Reference candidate | Delay the statement projection after the financial write has committed and measure the lag. | Use the stale projection to authorize spending. |
| [Commander](https://java-design-patterns.com/patterns/commander/) | Use case variant | Coordinate payment submission, lookup, and resumption and record which step completed. | Restart from the first step after every failure. |
| [Data Bus](https://java-design-patterns.com/patterns/data-bus/) | Isolated experiment | Distribute reconciliation information among components and trace its readers. | Put mutable balance on a shared global bus. |
| [Event Aggregator](https://java-design-patterns.com/patterns/event-aggregator/) | Isolated experiment | Subscribe to updates from several modules on a dashboard and unsubscribe on close. | Accumulate duplicate subscribers every time it opens. |
| [Event Queue](https://java-design-patterns.com/patterns/event-queue/) | Isolated experiment | Queue status updates and process them with limited capacity. | Rely on the volatile queue as the only record of money moved. |
| [Event Sourcing](https://java-design-patterns.com/patterns/event-sourcing/) | Use case variant | Rebuild a payment projection from events and check the final statement. | Resend the financial transfer during replay. |
| [Event-Based Asynchronous](https://java-design-patterns.com/patterns/event-based-asynchronous/) | Isolated experiment | Complete participant lookup by event and cancel when local interest expires. | Treat cancellation of the wait as cancellation of the Pix. |
| [Event-Driven Architecture](https://java-design-patterns.com/patterns/event-driven-architecture/) | Reference candidate | Publish confirmed settlement and update the statement and notification independently. | Make the ledger entry depend on notification success. |
| [Mediator](https://java-design-patterns.com/patterns/mediator/) | Use case variant | Coordinate reservation and lookup handlers while preserving responsibility boundaries. | Concentrate financial rules in a universal mediator. |
| [Memento](https://java-design-patterns.com/patterns/memento/) | Use case variant | Restore the initiation screen draft before submission. | Offer local undo for an already settled Pix. |
| [Microservices Idempotent Consumer](https://java-design-patterns.com/patterns/microservices-idempotent-consumer/) | Reference candidate | Redeliver the event after commit and before ACK and count a single local financial effect. | Record deduplication in memory or in a separate commit from the effect. |
| [Microservices Messaging](https://java-design-patterns.com/patterns/microservices-messaging/) | Reference candidate | Version envelopes between API and worker and consume an event from the previous version. | Identify a delivery by arrival time. |
| [Observer](https://java-design-patterns.com/patterns/observer/) | Use case variant | Use local dashboard observers and isolate failure of an optional observer. | Let a UI exception abort persistence. |
| [Poison Pill](https://java-design-patterns.com/patterns/poison-pill/) | Isolated experiment | Shut down an export worker with a sentinel message and check already accepted items. | Shut down all consumers while items still have no destination. |
| [Polling Pub/Sub](https://java-design-patterns.com/patterns/polling-publisher/) | Use case variant | Resume event polling from a durable cursor and reprocess a page boundary. | Advance the cursor before consolidating results. |
| [Publish-Subscribe](https://java-design-patterns.com/patterns/publish-subscribe/) | Reference candidate | Deliver settlement to two subscribers with independent queues and stop one of them. | Compete for the same queue while expecting both to receive everything. |
| [Saga](https://java-design-patterns.com/patterns/saga/) | Reference candidate | Coordinate reservation and release on definitive rejection and reconcile an uncertain outcome. | Release funds on timeout after the participant has already settled. |
| [State](https://java-design-patterns.com/patterns/state/) | Reference candidate | Simulate late confirmation and out-of-order messages while preserving terminal states. | Downgrade a settled Pix to pending because of a late message. |
| [Transactional Outbox](https://java-design-patterns.com/patterns/transactional-outbox/) | Reference candidate | Stop the process after writing payment and outbox but before publication, then resume the relay. | Write the payment and publish to the broker as two independent writes. |

## 06 · Concurrency and statement processing

A large statement arrives while the API accepts new payments. Run the exercises with bounded queues, cancellation, and controlled ordering.

**Module proof.** Use the same file with known identifiers and sums. Compare completeness, queue, memory, and recovery time after interrupting a worker.

| Pattern and source | Mode | Pix experiment | Counterexample to build |
| --- | --- | --- | --- |
| [Active Object](https://java-design-patterns.com/patterns/active-object/) | Isolated experiment | Serialize account commands in an active object and observe backlog and order. | Execute a concurrent release outside the queue. |
| [Actor Model](https://java-design-patterns.com/patterns/actor-model/) | Isolated experiment | Compare actors per account with reservations under a SQL lock, including process restart. | Assume the in-memory mailbox makes the reservation durable. |
| [Async Method Invocation](https://java-design-patterns.com/patterns/async-method-invocation/) | Isolated experiment | Start an asynchronous reconciliation lookup and observe completion, failure, and cancellation. | Discard the task and lose the lookup error. |
| [Balking](https://java-design-patterns.com/patterns/balking/) | Isolated experiment | Reject a second launch of the same batch while the first is active. | Silently discard another legitimate batch from the same day. |
| [Callback](https://java-design-patterns.com/patterns/callback/) | Isolated experiment | Receive a late lookup response and check the Pix identity and status. | Associate the callback with the last Pix started in the session. |
| [Double-Checked Locking](https://java-design-patterns.com/patterns/double-checked-locking/) | Isolated experiment | Initialize an immutable table of external codes concurrently and verify safe publication. | Publish a partially initialized table. |
| [Fork/Join](https://java-design-patterns.com/patterns/fork-join/) | Isolated experiment | Split a reconciliation file into blocks and check the total against sequential reading. | Split a line in half or count the boundary twice. |
| [Guarded Suspension](https://java-design-patterns.com/patterns/guarded-suspension/) | Isolated experiment | Wait for an available batch with explicit condition, cancellation, and deadline. | Hold a financial lock while waiting for the network. |
| [Half-Sync/Half-Async](https://java-design-patterns.com/patterns/half-sync-half-async/) | Isolated experiment | Separate asynchronous queue reception from transactional application with a concurrency limit. | Open a SQL transaction for every message before capacity is available. |
| [Leader-Followers](https://java-design-patterns.com/patterns/leader-followers/) | Isolated experiment | Rotate the worker waiting for the next item and measure work distribution. | Retain leadership throughout processing and block reception. |
| [Lockable Object](https://java-design-patterns.com/patterns/lockable-object/) | Isolated experiment | Protect a test accumulator in process and repeat with two instances. | Rely on an object lock to coordinate balances across processes. |
| [Master-Worker](https://java-design-patterns.com/patterns/master-worker/) | Isolated experiment | Distribute reconciliation partitions and reassign the work of a lost worker. | Mark the partition complete when distributing it. |
| [Monitor](https://java-design-patterns.com/patterns/monitor/) | Isolated experiment | Wake readers when a statement page becomes available and validate the condition on waking. | Treat the signal as proof that data exists for each reader. |
| [Object Pool](https://java-design-patterns.com/patterns/object-pool/) | Isolated experiment | Lend buffers for statement export and clear the contents on return. | Give the next consumer data from the previous statement. |
| [Producer-Consumer](https://java-design-patterns.com/patterns/producer-consumer/) | Use case variant | Produce reconciliation discrepancies faster than they can be written and bound the channel. | Use an unbounded in-memory queue for the entire file. |
| [Promise](https://java-design-patterns.com/patterns/promise/) | Use case variant | Represent an external lookup as a Task and propagate failure, cancellation, and result. | Complete the same promise successfully on every timeout. |
| [Reactor](https://java-design-patterns.com/patterns/reactor/) | Isolated experiment | Multiplex simulator connections and measure the effect of a blocking operation on the loop. | Run slow synchronous I/O inside the event handler. |
| [Thread-Pool Executor](https://java-design-patterns.com/patterns/thread-pool-executor/) | Isolated experiment | Limit workers exporting receipts and measure saturation and queue time. | Queue unlimited work in the API's shared pool. |
| [Thread-Specific Storage](https://java-design-patterns.com/patterns/thread-specific-storage/) | Isolated experiment | Compare per-thread data with per-operation context in concurrent asynchronous lookups. | Use the current thread to identify the payment after an await. |

## 07 · Capacity and slow dependencies

Saturate receipt export while payments are accepted. In another test, interrupt only the partner status query.

**Module proof.** Record accepted, rejected, pending, and completed volumes, p95, and backlog per operation. Repeat with the same load profile.

| Pattern and source | Mode | Pix experiment | Counterexample to build |
| --- | --- | --- | --- |
| [Backpressure](https://java-design-patterns.com/patterns/backpressure/) | Use case variant | Pause importer input when its channel fills and measure peak memory. | Continue reading the entire statement while the consumer is stopped. |
| [Bulkhead](https://java-design-patterns.com/patterns/microservices-bulkhead/) | Use case variant | Reserve independent capacity for settlement and export and saturate the exporter. | Let heavy reports exhaust all connections on the payment path. |
| [Circuit Breaker](https://java-design-patterns.com/patterns/circuit-breaker/) | Reference candidate | Open the partner lookup circuit, advance the clock, and test recovery probing. | Keep calling an unavailable partner on every read. |
| [Fallback](https://java-design-patterns.com/patterns/fallback/) | Reference candidate | Show the last known status in the portal with time and source. | Show settled as the default response when the partner is down. |
| [Fan-Out/Fan-In](https://java-design-patterns.com/patterns/fanout-fanin/) | Use case variant | Query independent discrepancy sources in parallel and identify missing responses. | Sum an incomplete response as if it represented the entire closing. |
| [Load Shedding](https://java-design-patterns.com/patterns/microservices-load-shedding/) | Isolated experiment | Reject optional export work under load before acceptance and measure recovery. | Discard already accepted payments to relieve the queue. |
| [Queue-Based Load Leveling](https://java-design-patterns.com/patterns/queue-based-load-leveling/) | Use case variant | Accumulate receipt requests in a durable queue and track the time to drain a spike. | Absorb the spike in memory and lose requests on restart. |
| [Rate Limiting](https://java-design-patterns.com/patterns/rate-limiting-pattern/) | Use case variant | Limit receipt lookups per client and test the window boundary. | Use a shared limit that one client consumes on behalf of all. |
| [Retry](https://java-design-patterns.com/patterns/retry/) | Reference candidate | Retry a transient lookup with a ceiling and deadline, retaining identity and querying the outcome of an uncertain submission. | Retry a debit across layers with a new identity on each attempt. |
| [Throttling](https://java-design-patterns.com/patterns/throttling/) | Use case variant | Pace exports to preserve Pix processing capacity and measure both flows. | Delay the API thread with a blocking wait. |

## 08 · Closing and in-memory simulation

Compare the ledger and statement by participant. Prepare a dataset with a duplicate message, partial refund, distinct payment of the same amount, and a real discrepancy.

**Module proof.** The fixture calculates the expected result in cents before loading data. Measure correctness first and cost second. The service map and tick-based clock are auxiliary experiments.

| Pattern and source | Mode | Pix experiment | Counterexample to build |
| --- | --- | --- | --- |
| [Acyclic Visitor](https://java-design-patterns.com/patterns/acyclic-visitor/) | Isolated experiment | Add discrepancy analysis for a transaction subtype and test types without that visitor. | Require changes to all visitors for every new optional analysis. |
| [Collection Pipeline](https://java-design-patterns.com/patterns/collection-pipeline/) | Isolated experiment | Filter, group, and sum transactions by account and participant with a deterministic dataset. | Eliminate legitimate payments of the same amount during deduplication. |
| [Composite](https://java-design-patterns.com/patterns/composite/) | Use case variant | Sum reconciliation batches and sub-batches in cents and check equality with the flat dataset. | Include the same sub-batch twice in the tree. |
| [Data Locality](https://java-design-patterns.com/patterns/data-locality/) | Isolated experiment | Compare contiguous layout and scattered objects when summing millions of synthetic transactions. | Attribute a performance gain to a version that read fewer records. |
| [Dirty Flag](https://java-design-patterns.com/patterns/dirty-flag/) | Use case variant | Recalculate statement totals when the transaction set changes. | Forget to invalidate the total when incorporating a refund. |
| [Double Buffer](https://java-design-patterns.com/patterns/double-buffer/) | Isolated experiment | Build the next dashboard image and swap it in one operation while readers are active. | Display counts from two moments as a single closing. |
| [Double Dispatch](https://java-design-patterns.com/patterns/double-dispatch/) | Isolated experiment | Combine transaction type and analysis type and verify the selected handler. | Dispatch every subtype through incorrect generic behavior. |
| [Flyweight](https://java-design-patterns.com/patterns/flyweight/) | Isolated experiment | Share immutable participant metadata among transactions and measure allocations. | Also share the individual Pix amount. |
| [Game Loop](https://java-design-patterns.com/patterns/game-loop/) | Isolated experiment | Advance the simulator's virtual clock in ticks and reproduce the same sequence of delays. | Use the machine clock to decide when the fixture settles. |
| [Iterator](https://java-design-patterns.com/patterns/iterator/) | Use case variant | Traverse a paginated statement under concurrent inserts and check IDs in a defined window. | Paginate in an unstable order and lose or repeat rows. |
| [MapReduce](https://java-design-patterns.com/patterns/map-reduce/) | Isolated experiment | Reduce partial sums by participant and compare cent by cent with serial reduction. | Count delivery attempts as distinct payments. |
| [Pipeline](https://java-design-patterns.com/patterns/pipeline/) | Use case variant | Read, validate, group, and compare the partner file with the local ledger. | Publish a closing before knowing whether the file is complete. |
| [Spatial Partition](https://java-design-patterns.com/patterns/spatial-partition/) | Isolated experiment | Index fictional Pix service points on a support map and check neighbors at a cell boundary. | Search only the current cell and omit the nearest point. |
| [Update Method](https://java-design-patterns.com/patterns/update-method/) | Isolated experiment | Update simulated entities once per tick and verify independence from entity order. | Use list position to define actual settlement order. |
| [Visitor](https://java-design-patterns.com/patterns/visitor/) | Use case variant | Add auditing for payments, refunds, and reservations and verify coverage by type. | Ignore a new type and publish an incorrect total without warning. |

## 09 · Operations and topology

Start two replicas and correlate the same Pix during a leader change, cache refresh, and collector outage.

**Module proof.** Restart one process at a time. Check the health of the others, effect counts, leadership token, and observability gaps.

| Pattern and source | Mode | Pix experiment | Counterexample to build |
| --- | --- | --- | --- |
| [Ambassador](https://java-design-patterns.com/patterns/ambassador/) | Isolated experiment | Attach a dedicated outbound proxy to the application and measure actual connections and attempts. | Configure retries in the proxy and client without a shared budget. |
| [Caching](https://java-design-patterns.com/patterns/caching/) | Reference candidate | Warm only the receipt lookup cache and test TTL, expiration, and rebuilding. | Authorize spending using a balance from a stale cache. |
| [Feature Toggle](https://java-design-patterns.com/patterns/feature-toggle/) | Reference candidate | Enable a statement projection by stable cohort and compare responses before promotion. | Switch implementations midway through the same financial operation. |
| [Health Check](https://java-design-patterns.com/patterns/health-check/) | Reference candidate | Distinguish API readiness from liveness and observe the effect of broker unavailability. | Restart the API in a loop even while the outbox accepts new writes. |
| [Leader Election](https://java-design-patterns.com/patterns/leader-election/) | Isolated experiment | Take over reconciliation leadership after a pause and block the old leader's writes with a token validated in storage. | Accept a write from someone who has lost the lease. |
| [Microservices API Gateway](https://java-design-patterns.com/patterns/microservices-api-gateway/) | Use case variant | Route payments and receipts through the gateway while preserving correlation and the idempotency key. | Generate another key when forwarding the same initiation. |
| [Microservices Distributed Tracing](https://java-design-patterns.com/patterns/microservices-distributed-tracing/) | Reference candidate | Propagate context between API, relay, and worker with links between publication and consumption. | Create disconnected traces that prevent locating the redelivered event. |
| [Microservices Log Aggregation](https://java-design-patterns.com/patterns/microservices-log-aggregation/) | Reference candidate | Reconstruct a timeline by payment identity without logging personal data. | Use only timestamps to join logs of concurrent payments. |
| [Microservices Pattern - Self-Registration](https://java-design-patterns.com/patterns/microservices-self-registration/) | Isolated experiment | Register temporary lookup workers and remove expired registrations. | Continue sending lookups to instances that have already stopped. |
| [Registry](https://java-design-patterns.com/patterns/registry/) | Use case variant | Register participant adapters by key and test collisions and missing entries. | Silently choose the last duplicate registration. |
| [Sharding](https://java-design-patterns.com/patterns/sharding/) | Isolated experiment | Partition statements by account and demonstrate the cost of reconciling two participants or repartitioning. | Choose a partition by amount and concentrate popular transfers. |
| [Strangler](https://java-design-patterns.com/patterns/strangler/) | Use case variant | Gradually replace receipt lookup while comparing both reads. | Duplicate payment writes to validate the migration. |

## 10 · Principles and composition in C#

Replace the transport and clock without changing the balance rule. Work with OOP, SRP, OCP, LSP, ISP, DIP, dependency injection, and project references.

**Module proof.** An architecture test verifies dependency direction. Shared suites exercise substitutability. Experiments with global state also run in parallel.

| Pattern and source | Mode | Pix experiment | Counterexample to build |
| --- | --- | --- | --- |
| [Arrange/Act/Assert](https://java-design-patterns.com/patterns/arrange-act-assert/) | Reference candidate | Name setup, injected failure, and assertion for a duplicate Pix in an xUnit fixture. | Mix several transport failures and infer a single cause. |
| [Clean Architecture](https://java-design-patterns.com/patterns/clean-architecture/) | Isolated experiment | Enforce in an architecture test that balance rules do not depend on ASP.NET or the ORM. | Pass HTTP entities into the financial core. |
| [Delegation](https://java-design-patterns.com/patterns/delegation/) | Isolated experiment | Delegate normalization to the key type and test every entry point. | Copy normalization into every adapter. |
| [Dependency Injection](https://java-design-patterns.com/patterns/dependency-injection/) | Reference candidate | Inject clock, repository, and transport during composition and repeat the same failure window. | Create real dependencies inside the reservation rule. |
| [Execute Around](https://java-design-patterns.com/patterns/execute-around/) | Isolated experiment | Wrap resource acquisition and release around execution and throw an error midway through reconciliation. | Leave a connection open after an exception. |
| [Hexagonal Architecture](https://java-design-patterns.com/patterns/hexagonal-architecture/) | Reference candidate | Run the same lookup port through an in-memory fixture and the simulator's HTTP adapter. | Model the core after the partner's JSON. |
| [Layered Architecture](https://java-design-patterns.com/patterns/layered-architecture/) | Isolated experiment | Compare a simple layered lookup path and count dependencies and mappings. | Allow presentation to bypass directly to the reservations table. |
| [Marker Interface](https://java-design-patterns.com/patterns/marker-interface/) | Isolated experiment | Mark messages eligible for redrive and exercise the behavior of a new message. | Treat the marker as sufficient proof of financial idempotency. |
| [Monolithic Architecture](https://java-design-patterns.com/patterns/monolithic-architecture/) | Reference candidate | Host initiation, balance, and statement modules together and verify their boundaries. | Allow each module to write directly to the others' tables. |
| [Monostate](https://java-design-patterns.com/patterns/monostate/) | Directed contrast | Run two scenarios with different participant configurations in the same process. | Share static fields among apparently independent objects. |
| [Multiton](https://java-design-patterns.com/patterns/multiton/) | Isolated experiment | Study per-participant instances with expiration and measure registry cardinality. | Keep an eternal instance for every received identifier. |
| [Mute Idiom](https://java-design-patterns.com/patterns/mute-idiom/) | Directed contrast | Compare failure handling in an optional notification and a financial entry. | Indiscriminately suppress persistence exceptions. |
| [Object Mother](https://java-design-patterns.com/patterns/object-mother/) | Use case variant | Create readable fixtures for accepted, rejected, and reconciling Pix payments and verify independence. | Reuse the same mutable account in parallel tests. |
| [Onion Architecture](https://java-design-patterns.com/patterns/onion-architecture/) | Isolated experiment | Test whether the reservation use case remains executable when the entire outer layer is replaced by doubles. | Put ORM types in the innermost contract and require a database in the rule test. |
| [Resource Acquisition Is Initialization (RAII)](https://java-design-patterns.com/patterns/resource-acquisition-is-initialization/) | Isolated experiment | Use using/await using to close statement streaming resources after cancellation. | Leave readers open when the operator cancels. |
| [Servant](https://java-design-patterns.com/patterns/servant/) | Isolated experiment | Reuse a masked identifier formatter across different receipt types. | Push balance mutation into an ownerless utility. |
| [Service Layer](https://java-design-patterns.com/patterns/service-layer/) | Reference candidate | Coordinate initiation with a local transaction and external port through explicit use cases. | Accumulate lookup, presentation, and persistence in one universal class. |
| [Service Locator](https://java-design-patterns.com/patterns/service-locator/) | Directed contrast | Compare service locator and constructor resolution when replacing the repository in a test. | Discover the balance dependency only at runtime. |
| [Singleton](https://java-design-patterns.com/patterns/singleton/) | Isolated experiment | Compare an immutable code catalog with global deduplication state and restart the host. | Use an in-memory singleton as durable effect history. |
| [Subclass Sandbox](https://java-design-patterns.com/patterns/subclass-sandbox/) | Isolated experiment | Offer limited primitives for variations in simulated participant behavior. | Let the subclass modify the PSP ledger directly. |
| [Trampoline](https://java-design-patterns.com/patterns/trampoline/) | Isolated experiment | Traverse a long synthetic chain of reconciliation references without overflowing the stack. | Use unbounded recursion without cycle detection. |
| [Twin](https://java-design-patterns.com/patterns/twin/) | Isolated experiment | Split an experimental receipt adapter with two capabilities through composition and compare the simple alternative. | Keep two twin objects with divergent payment state. |

## 11 · Payer and reconciliation portal

Design payer queries and, in a study profile, an operator view with explicit missing data and discrepancies within the same product.

**Module proof.** Fix the HTTP contract, characterize the screen state, and cover a journey through the browser boundary. Delayed responses must not replace a more recent confirmation.

| Pattern and source | Mode | Pix experiment | Counterexample to build |
| --- | --- | --- | --- |
| [Backends For Frontends](https://java-design-patterns.com/patterns/backends-for-frontends/) | Isolated experiment | Offer the app a summary view and the operator a reconciliation view with the same financial states. | Reimplement the settlement decision in each backend. |
| [Bloc](https://java-design-patterns.com/patterns/bloc/) | Isolated experiment | Reduce Pix screen events to editing, submission, and tracking states with a reproducible sequence. | Let a repeated click regenerate the in-flight intent. |
| [Client Session](https://java-design-patterns.com/patterns/client-session/) | Isolated experiment | Persist a synthetic draft on the client and revalidate fields on the server. | Accept balance or authorization supplied by the browser. |
| [Composite View](https://java-design-patterns.com/patterns/composite-view/) | Isolated experiment | Compose receipt and timeline and indicate a section that is still unavailable. | Hide an existing confirmation when a secondary section fails. |
| [Flux](https://java-design-patterns.com/patterns/flux/) | Isolated experiment | Record dashboard actions and reconstruct the visual sequence of a late response. | Allow direct state mutations visible to only one component. |
| [Front Controller](https://java-design-patterns.com/patterns/front-controller/) | Use case variant | Centralize portal route dispatch and test a nonexistent resource. | Put refund rules in the central controller. |
| [Intercepting Filter](https://java-design-patterns.com/patterns/intercepting-filter/) | Reference candidate | Chain correlation and masking and check their order in error responses. | Log the original payload before applying masking. |
| [Microservices Aggregator](https://java-design-patterns.com/patterns/microservices-aggregrator/) | Use case variant | Compose payment, receipt, and notification while preserving the source of each status. | Treat notification service failure as a rejected payment. |
| [Microservices Client-Side UI Composition](https://java-design-patterns.com/patterns/microservices-client-side-ui-composition/) | Isolated experiment | Assemble statement and support modules on the client and stop one module during lookup. | Make the statement depend on loading the entire support dashboard. |
| [Model-View-Controller (MVC)](https://java-design-patterns.com/patterns/model-view-controller/) | Isolated experiment | Present the receipt in two formats without duplicating the payment status rule. | Calculate terminal status in the view. |
| [Model-View-Intent (MVI)](https://java-design-patterns.com/patterns/model-view-intent/) | Isolated experiment | Replay screen refresh intents and ignore stale out-of-order responses. | Overwrite a confirmed result with the response to an earlier lookup. |
| [Model-View-Presenter (MVP)](https://java-design-patterns.com/patterns/model-view-presenter/) | Isolated experiment | Test the reconciliation presenter with a fake view and missing-data cases. | Require a browser to verify every presentation rule. |
| [Model-View-ViewModel](https://java-design-patterns.com/patterns/model-view-viewmodel/) | Isolated experiment | Test binding and action enablement for the draft and settled Pix. | Use only a button's state as the authorization rule. |
| [Naked Objects](https://java-design-patterns.com/patterns/naked-objects/) | Isolated experiment | Generate an administrative screen from the object and compare exposed commands. | Expose balance and status setters as support actions. |
| [Page Controller](https://java-design-patterns.com/patterns/page-controller/) | Isolated experiment | Isolate the discrepancy page flow and test routes and validation. | Copy discrepancy resolution rules to each page. |
| [Page Object](https://java-design-patterns.com/patterns/page-object/) | Isolated experiment | Model Pix initiation and receipt lookup actions in a Page Object and change internal selectors. | Put financial assertions in a helper that always passes. |
| [Partial Response](https://java-design-patterns.com/patterns/partial-response/) | Use case variant | Allow selecting statement fields and test required field presence and query cost. | Load all documents and discard fields afterward. |
| [Presentation Model](https://java-design-patterns.com/patterns/presentation-model/) | Isolated experiment | Derive tracking text from a known result and lookup time. | Show financial success when only local acceptance occurred. |
| [Server Session](https://java-design-patterns.com/patterns/server-session/) | Isolated experiment | Recover the draft by session and initiate the same Pix on two devices with the same logical key. | Use the session ID as the payment identity. |
| [Service to Worker](https://java-design-patterns.com/patterns/service-to-worker/) | Isolated experiment | Separate dispatch, lookup execution, and portal rendering. | Execute a new transaction during rendering. |
| [Session Facade](https://java-design-patterns.com/patterns/session-facade/) | Isolated experiment | Group read operations in a support session and measure network calls. | Keep a financial transaction open throughout the operator's session. |
| [Template View](https://java-design-patterns.com/patterns/templateview/) | Isolated experiment | Render receipts for small and large amounts using the pt-BR culture. | Convert a formatted amount back from text for accounting. |
| [View Helper](https://java-design-patterns.com/patterns/view-helper/) | Isolated experiment | Extract time and BRL formatting without modifying the original data. | Put financial transition rules in the view helper. |

## Additional exercises

| Topic | Experiment | Counterexample |
| --- | --- | --- |
| Sidecar | Attach a collector in a sidecar container to the API Pod. Scale from one to two replicas and count two sidecars. Restart a collector, keep the Pix traceable through the ledger, and measure telemetry gaps. | Embed the blocking exporter in the financial transaction. |
| Transactional inbox | Consume the same eventId in parallel. Commit both consumer-specific uniqueness and the local ledger entry in one SQL transaction. | Persist the marker before the entry and lose the effect after a crash. |
| Dead-letter and redrive | Isolate an incompatible message, reprocess it after correction, preserve its identity, and check the sequence of Pix states. | Requeue indefinitely or change the identity to bypass deduplication. |
| HTTP command idempotency | Use a client and operation scope, stable key, and content hash. Repeat identical or different content and document the retention window. | Mistake two legitimate transfers of the same amount for a retry. |
| Fencing | Give leadership to another reconciler after the lease expires and submit a delayed write with the old token. | Let the former leader overwrite the latest reconciliation. |
| Event contract evolution | Test a new producer with an older consumer and replay the old schema while preserving identity and meaning. | Reuse a published field with a different monetary unit. |

## Suggested starting order

1. Initiate a Pix using a synthetic balance and write the Money, reservation, and identity properties. Also create a distinct transfer with the same amount and destination.
2. Publish via Outbox, simulate losing the response after external settlement, and reconcile using the same identifier. Count ledger entries and query the simulator’s independent statement.
3. Trigger redelivery after commit and before ACK. Refund part of the amount in a new operation and observe the original payment.
4. Delay the statement projection, saturate export, and restart the telemetry sidecar. Investigate availability, correctness, and visibility in three separate exercises.
