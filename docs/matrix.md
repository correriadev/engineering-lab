# Engineering Lab Pix — matrix of 192 patterns

Each entry in the English index links to its source. The matrix lists curricular priority and a Pix exercise. The companion guide details each module’s scenario, modality, and individual counterexample. [Catalogue index](https://java-design-patterns.com/patterns/)

**Path.** 23 GoF fundamentals, 38 core-track patterns, 46 comparative patterns, and 85 electives. Priority indicates study order. A pattern enters the critical path only when a requirement justifies its cost. The main profile operates a simulated payer PSP. The portal, performance, and alternative topologies have their own fixtures.

## GoF · creation, structure, and behavior (23)

| Entry | Priority | Module | Proposed application |
| --- | --- | --- | --- |
| [Abstract Factory](https://java-design-patterns.com/patterns/abstract-factory/) | GoF fundamentals | 01 | Build compatible initiator and validator families for key or account details. |
| [Adapter](https://java-design-patterns.com/patterns/adapter/) | GoF fundamentals | 03 | Translate simulated participant statuses and exercise every mapping. |
| [Bridge](https://java-design-patterns.com/patterns/bridge/) | GoF fundamentals | 01 | Combine receipt formats with delivery channels and add a format. |
| [Builder](https://java-design-patterns.com/patterns/builder/) | GoF fundamentals | 01 | Build two payments with the same builder and change the second. |
| [Chain of Responsibility](https://java-design-patterns.com/patterns/chain-of-responsibility/) | GoF fundamentals | 02 | Order amount, balance, and limit checks and test exactly at the local limit. |
| [Command](https://java-design-patterns.com/patterns/command/) | GoF fundamentals | 05 | Record an initiation command with immutable data and repeat the same intent. |
| [Composite](https://java-design-patterns.com/patterns/composite/) | GoF fundamentals | 08 | Sum reconciliation batches and sub-batches in cents and check equality with the flat dataset. |
| [Decorator](https://java-design-patterns.com/patterns/decorator/) | GoF fundamentals | 02 | Measure each attempt when wrapping the adapter with telemetry and retry. |
| [Facade](https://java-design-patterns.com/patterns/facade/) | GoF fundamentals | 03 | Offer a consolidated payment and receipt lookup with explicit partial unavailability. |
| [Factory Method](https://java-design-patterns.com/patterns/factory-method/) | GoF fundamentals | 01 | Add a compact receipt creator while retaining existing consumers. |
| [Flyweight](https://java-design-patterns.com/patterns/flyweight/) | GoF fundamentals | 08 | Share immutable participant metadata among transactions and measure allocations. |
| [Interpreter](https://java-design-patterns.com/patterns/interpreter/) | GoF fundamentals | 02 | Interpret a restricted grammar for fictional limits and test operator precedence. |
| [Iterator](https://java-design-patterns.com/patterns/iterator/) | GoF fundamentals | 08 | Traverse a paginated statement under concurrent inserts and check IDs in a defined window. |
| [Mediator](https://java-design-patterns.com/patterns/mediator/) | GoF fundamentals | 05 | Coordinate reservation and lookup handlers while preserving responsibility boundaries. |
| [Memento](https://java-design-patterns.com/patterns/memento/) | GoF fundamentals | 05 | Restore the initiation screen draft before submission. |
| [Observer](https://java-design-patterns.com/patterns/observer/) | GoF fundamentals | 05 | Use local dashboard observers and isolate failure of an optional observer. |
| [Prototype](https://java-design-patterns.com/patterns/prototype/) | GoF fundamentals | 01 | Clone a payment fixture for another account and compare internal collections. |
| [Proxy](https://java-design-patterns.com/patterns/proxy/) | GoF fundamentals | 03 | Control access to the receipt document and count repeated reads. |
| [Singleton](https://java-design-patterns.com/patterns/singleton/) | GoF fundamentals | 10 | Compare an immutable code catalog with global deduplication state and restart the host. |
| [State](https://java-design-patterns.com/patterns/state/) | GoF fundamentals | 05 | Simulate late confirmation and out-of-order messages while preserving terminal states. |
| [Strategy](https://java-design-patterns.com/patterns/strategy/) | GoF fundamentals | 02 | Replace the local limit decision algorithm while keeping the same input contract. |
| [Template Method](https://java-design-patterns.com/patterns/template-method/) | GoF fundamentals | 02 | Reuse import steps for two external statement formats. |
| [Visitor](https://java-design-patterns.com/patterns/visitor/) | GoF fundamentals | 08 | Add auditing for payments, refunds, and reservations and verify coverage by type. |

## Reliable delivery and coordination (14)

| Entry | Priority | Module | Proposed application |
| --- | --- | --- | --- |
| [Commander](https://java-design-patterns.com/patterns/commander/) | Comparative experiment | 05 | Coordinate payment submission, lookup, and resumption and record which step completed. |
| [Data Bus](https://java-design-patterns.com/patterns/data-bus/) | Comparative experiment | 05 | Distribute reconciliation information among components and trace its readers. |
| [Event Aggregator](https://java-design-patterns.com/patterns/event-aggregator/) | Comparative experiment | 05 | Subscribe to updates from several modules on a dashboard and unsubscribe on close. |
| [Event-Based Asynchronous](https://java-design-patterns.com/patterns/event-based-asynchronous/) | Comparative experiment | 05 | Complete participant lookup by event and cancel when local interest expires. |
| [Event-Driven Architecture](https://java-design-patterns.com/patterns/event-driven-architecture/) | Core track | 05 | Publish confirmed settlement and update the statement and notification independently. |
| [Event Queue](https://java-design-patterns.com/patterns/event-queue/) | Comparative experiment | 05 | Queue status updates and process them with limited capacity. |
| [Microservices Idempotent Consumer](https://java-design-patterns.com/patterns/microservices-idempotent-consumer/) | Core track | 05 | Redeliver the event after commit and before ACK and count a single local financial effect. |
| [Microservices Messaging](https://java-design-patterns.com/patterns/microservices-messaging/) | Core track | 05 | Version envelopes between API and worker and consume an event from the previous version. |
| [Poison Pill](https://java-design-patterns.com/patterns/poison-pill/) | Comparative experiment | 05 | Shut down an export worker with a sentinel message and check already accepted items. |
| [Polling Pub/Sub](https://java-design-patterns.com/patterns/polling-publisher/) | Comparative experiment | 05 | Resume event polling from a durable cursor and reprocess a page boundary. |
| [Publish-Subscribe](https://java-design-patterns.com/patterns/publish-subscribe/) | Core track | 05 | Deliver settlement to two subscribers with independent queues and stop one of them. |
| [Queue-Based Load Leveling](https://java-design-patterns.com/patterns/queue-based-load-leveling/) | Core track | 07 | Accumulate receipt requests in a durable queue and track the time to drain a spike. |
| [Saga](https://java-design-patterns.com/patterns/saga/) | Core track | 05 | Coordinate reservation and release on definitive rejection and reconcile an uncertain outcome. |
| [Transactional Outbox](https://java-design-patterns.com/patterns/transactional-outbox/) | Core track | 05 | Stop the process after writing payment and outbox but before publication, then resume the relay. |

## Resilience and load control (8)

| Entry | Priority | Module | Proposed application |
| --- | --- | --- | --- |
| [Backpressure](https://java-design-patterns.com/patterns/backpressure/) | Core track | 07 | Pause importer input when its channel fills and measure peak memory. |
| [Circuit Breaker](https://java-design-patterns.com/patterns/circuit-breaker/) | Core track | 07 | Open the partner lookup circuit, advance the clock, and test recovery probing. |
| [Fallback](https://java-design-patterns.com/patterns/fallback/) | Core track | 07 | Show the last known status in the portal with time and source. |
| [Bulkhead](https://java-design-patterns.com/patterns/microservices-bulkhead/) | Core track | 07 | Reserve independent capacity for settlement and export and saturate the exporter. |
| [Load Shedding](https://java-design-patterns.com/patterns/microservices-load-shedding/) | Core track | 07 | Reject optional export work under load before acceptance and measure recovery. |
| [Rate Limiting](https://java-design-patterns.com/patterns/rate-limiting-pattern/) | Core track | 07 | Limit receipt lookups per client and test the window boundary. |
| [Retry](https://java-design-patterns.com/patterns/retry/) | Core track | 07 | Retry a transient lookup with a ceiling and deadline, retaining identity and querying the outcome of an uncertain submission. |
| [Throttling](https://java-design-patterns.com/patterns/throttling/) | Comparative experiment | 07 | Pace exports to preserve Pix processing capacity and measure both flows. |

## Data, history, and concurrent writes (20)

| Entry | Priority | Module | Proposed application |
| --- | --- | --- | --- |
| [Caching](https://java-design-patterns.com/patterns/caching/) | Core track | 09 | Warm only the receipt lookup cache and test TTL, expiration, and rebuilding. |
| [Command Query Responsibility Segregation (CQRS)](https://java-design-patterns.com/patterns/command-query-responsibility-segregation/) | Core track | 05 | Delay the statement projection after the financial write has committed and measure the lag. |
| [DAO Factory](https://java-design-patterns.com/patterns/dao-factory/) | Elective study | 04 | Switch the DAO family used by a fixture and verify transactional semantics. |
| [Data Access Object (DAO)](https://java-design-patterns.com/patterns/data-access-object/) | Comparative experiment | 04 | Read and write transactions through explicit data access and test query boundaries. |
| [Data Mapper](https://java-design-patterns.com/patterns/data-mapper/) | Comparative experiment | 04 | Reconstruct a payment from SQL rows and check currency and version. |
| [Event Sourcing](https://java-design-patterns.com/patterns/event-sourcing/) | Core track | 05 | Rebuild a payment projection from events and check the final statement. |
| [Identity Map](https://java-design-patterns.com/patterns/identity-map/) | Elective study | 04 | Load the same reservation twice in a unit of work and compare references. |
| [Lazy Loading](https://java-design-patterns.com/patterns/lazy-loading/) | Elective study | 04 | Count queries when opening details for one Pix and when listing one hundred. |
| [Metadata Mapping](https://java-design-patterns.com/patterns/metadata-mapping/) | Elective study | 04 | Evolve external identifier mapping while preserving previously stored data. |
| [Optimistic Offline Lock](https://java-design-patterns.com/patterns/optimistic-offline-lock/) | Core track | 04 | Start two reservations against the same balance and check the version and final amount. |
| [Repository](https://java-design-patterns.com/patterns/repository/) | Core track | 04 | Load the aggregate controlling the reservation and save under concurrency. |
| [Serialized Entity](https://java-design-patterns.com/patterns/serialized-entity/) | Elective study | 04 | Persist aggregate snapshots and test reading the previous format. |
| [Serialized LOB](https://java-design-patterns.com/patterns/serialized-lob/) | Elective study | 04 | Store an external envelope as a serialized document and measure the cost of finding a discrepancy. |
| [Sharding](https://java-design-patterns.com/patterns/sharding/) | Comparative experiment | 09 | Partition statements by account and demonstrate the cost of reconciling two participants or repartitioning. |
| [Single Table Inheritance](https://java-design-patterns.com/patterns/single-table-inheritance/) | Elective study | 04 | Map payments and refunds with a discriminator and test required fields by type. |
| [Table Inheritance](https://java-design-patterns.com/patterns/table-inheritance/) | Elective study | 04 | Map transaction types to related tables and count joins in the statement. |
| [Table Module](https://java-design-patterns.com/patterns/table-module/) | Elective study | 04 | Reconcile a batch through table operations and compare with per-item calculation. |
| [Unit of Work](https://java-design-patterns.com/patterns/unit-of-work/) | Core track | 04 | Write reservation, payment, and outbox in the same transaction and abort before commit. |
| [Version Number](https://java-design-patterns.com/patterns/version-number/) | Core track | 04 | Apply projection updates v2 and then v1 and check the published version. |
| [Write-Ahead Log](https://java-design-patterns.com/patterns/write-ahead-log/) | Comparative experiment | 04 | In educational storage, interrupt after writing the log and before applying the entry, then recover. |

## Topology, operations, and evolution (10)

| Entry | Priority | Module | Proposed application |
| --- | --- | --- | --- |
| [Ambassador](https://java-design-patterns.com/patterns/ambassador/) | Core track | 09 | Attach a dedicated outbound proxy to the application and measure actual connections and attempts. |
| [Fan-Out/Fan-In](https://java-design-patterns.com/patterns/fanout-fanin/) | Comparative experiment | 07 | Query independent discrepancy sources in parallel and identify missing responses. |
| [Feature Toggle](https://java-design-patterns.com/patterns/feature-toggle/) | Core track | 09 | Enable a statement projection by stable cohort and compare responses before promotion. |
| [Health Check](https://java-design-patterns.com/patterns/health-check/) | Core track | 09 | Distinguish API readiness from liveness and observe the effect of broker unavailability. |
| [Leader Election](https://java-design-patterns.com/patterns/leader-election/) | Comparative experiment | 09 | Take over reconciliation leadership after a pause and block the old leader's writes with a token validated in storage. |
| [Microservices API Gateway](https://java-design-patterns.com/patterns/microservices-api-gateway/) | Comparative experiment | 09 | Route payments and receipts through the gateway while preserving correlation and the idempotency key. |
| [Microservices Distributed Tracing](https://java-design-patterns.com/patterns/microservices-distributed-tracing/) | Core track | 09 | Propagate context between API, relay, and worker with links between publication and consumption. |
| [Microservices Log Aggregation](https://java-design-patterns.com/patterns/microservices-log-aggregation/) | Core track | 09 | Reconstruct a timeline by payment identity without logging personal data. |
| [Microservices Pattern - Self-Registration](https://java-design-patterns.com/patterns/microservices-self-registration/) | Comparative experiment | 09 | Register temporary lookup workers and remove expired registrations. |
| [Strangler](https://java-design-patterns.com/patterns/strangler/) | Core track | 09 | Gradually replace receipt lookup while comparing both reads. |

## Domain, architecture, and interfaces (31)

| Entry | Priority | Module | Proposed application |
| --- | --- | --- | --- |
| [Anti-Corruption Layer](https://java-design-patterns.com/patterns/anti-corruption-layer/) | Core track | 03 | Isolate vocabulary, units, and errors from two simulated providers. |
| [Backends For Frontends](https://java-design-patterns.com/patterns/backends-for-frontends/) | Comparative experiment | 11 | Offer the app a summary view and the operator a reconciliation view with the same financial states. |
| [Clean Architecture](https://java-design-patterns.com/patterns/clean-architecture/) | Comparative experiment | 10 | Enforce in an architecture test that balance rules do not depend on ASP.NET or the ORM. |
| [Composite Entity](https://java-design-patterns.com/patterns/composite-entity/) | Elective study | 04 | Persist a reservation header and items and check consistency after aborting the write. |
| [Context Object](https://java-design-patterns.com/patterns/context-object/) | Elective study | 03 | Propagate correlation and call deadline per request, including two concurrent requests. |
| [Converter](https://java-design-patterns.com/patterns/converter/) | Elective study | 01 | Round-trip an external amount in cents and an internal amount in reais. |
| [Data Transfer Object (DTO)](https://java-design-patterns.com/patterns/data-transfer-object/) | Comparative experiment | 03 | Project only agreed data in the payment lookup response. |
| [Dependency Injection](https://java-design-patterns.com/patterns/dependency-injection/) | Core track | 10 | Inject clock, repository, and transport during composition and repeat the same failure window. |
| [Domain Model](https://java-design-patterns.com/patterns/domain-model/) | Core track | 02 | Model reservation, confirmation, and release with balance invariants. |
| [Gateway](https://java-design-patterns.com/patterns/gateway/) | Core track | 03 | Expose submission and lookup by external identity and simulate a lost response after acceptance. |
| [Hexagonal Architecture](https://java-design-patterns.com/patterns/hexagonal-architecture/) | Core track | 10 | Run the same lookup port through an in-memory fixture and the simulator's HTTP adapter. |
| [Immutable](https://java-design-patterns.com/patterns/immutable/) | Comparative experiment | 01 | Share an accepted payment snapshot among readers and apply a separate update. |
| [Layered Architecture](https://java-design-patterns.com/patterns/layered-architecture/) | Comparative experiment | 10 | Compare a simple layered lookup path and count dependencies and mappings. |
| [Microservices Aggregator](https://java-design-patterns.com/patterns/microservices-aggregrator/) | Comparative experiment | 11 | Compose payment, receipt, and notification while preserving the source of each status. |
| [Money](https://java-design-patterns.com/patterns/money/) | Core track | 01 | Represent BRL in cents or decimal with explicit scale and test R$ 0.01. |
| [Monolithic Architecture](https://java-design-patterns.com/patterns/monolithic-architecture/) | Core track | 10 | Host initiation, balance, and statement modules together and verify their boundaries. |
| [Notification](https://java-design-patterns.com/patterns/notification/) | Comparative experiment | 02 | Collect input errors in an initiation response without creating a payment. |
| [Onion Architecture](https://java-design-patterns.com/patterns/onion-architecture/) | Comparative experiment | 10 | Test whether the reservation use case remains executable when the entire outer layer is replaced by doubles. |
| [Parameter Object](https://java-design-patterns.com/patterns/parameter-object/) | Elective study | 01 | Group payer, recipient, and amount into named parameters and test swapped identities. |
| [Partial Response](https://java-design-patterns.com/patterns/partial-response/) | Comparative experiment | 11 | Allow selecting statement fields and test required field presence and query cost. |
| [Registry](https://java-design-patterns.com/patterns/registry/) | Comparative experiment | 09 | Register participant adapters by key and test collisions and missing entries. |
| [Rule Engine](https://java-design-patterns.com/patterns/rule-engine/) | Comparative experiment | 02 | Version a local policy and reprocess the same example with both versions. |
| [Separated Interface](https://java-design-patterns.com/patterns/separated-interface/) | Comparative experiment | 03 | Define the settlement lookup port in the consumer and connect two implementations. |
| [Service Layer](https://java-design-patterns.com/patterns/service-layer/) | Comparative experiment | 10 | Coordinate initiation with a local transaction and external port through explicit use cases. |
| [Service Locator](https://java-design-patterns.com/patterns/service-locator/) | Comparative experiment | 10 | Compare service locator and constructor resolution when replacing the repository in a test. |
| [Service Stub](https://java-design-patterns.com/patterns/service-stub/) | Core track | 03 | Program rejection, delay, and a new optional field with corresponding Bruno cases. |
| [Special Case](https://java-design-patterns.com/patterns/special-case/) | Elective study | 02 | Model an unknown external outcome and send it to reconciliation. |
| [Specification](https://java-design-patterns.com/patterns/specification/) | Core track | 02 | Compose reservation eligibility rules and test cents at the limit boundary. |
| [Tolerant Reader](https://java-design-patterns.com/patterns/tolerant-reader/) | Core track | 03 | Read an external payload with an extra field and reject a missing required identifier. |
| [Transaction Script](https://java-design-patterns.com/patterns/transaction-script/) | Comparative experiment | 02 | Implement a simple reservation in a transaction and measure the diff when partial refunds are introduced. |
| [Value Object](https://java-design-patterns.com/patterns/value-object/) | Core track | 01 | Compare two account references by the same normalized value. |

## Concurrent execution and performance (27)

| Entry | Priority | Module | Proposed application |
| --- | --- | --- | --- |
| [Active Object](https://java-design-patterns.com/patterns/active-object/) | Comparative experiment | 06 | Serialize account commands in an active object and observe backlog and order. |
| [Actor Model](https://java-design-patterns.com/patterns/actor-model/) | Comparative experiment | 06 | Compare actors per account with reservations under a SQL lock, including process restart. |
| [Async Method Invocation](https://java-design-patterns.com/patterns/async-method-invocation/) | Comparative experiment | 06 | Start an asynchronous reconciliation lookup and observe completion, failure, and cancellation. |
| [Balking](https://java-design-patterns.com/patterns/balking/) | Comparative experiment | 06 | Reject a second launch of the same batch while the first is active. |
| [Callback](https://java-design-patterns.com/patterns/callback/) | Elective study | 06 | Receive a late lookup response and check the Pix identity and status. |
| [Data Locality](https://java-design-patterns.com/patterns/data-locality/) | Elective study | 08 | Compare contiguous layout and scattered objects when summing millions of synthetic transactions. |
| [Dirty Flag](https://java-design-patterns.com/patterns/dirty-flag/) | Comparative experiment | 08 | Recalculate statement totals when the transaction set changes. |
| [Double Buffer](https://java-design-patterns.com/patterns/double-buffer/) | Elective study | 08 | Build the next dashboard image and swap it in one operation while readers are active. |
| [Double-Checked Locking](https://java-design-patterns.com/patterns/double-checked-locking/) | Comparative experiment | 06 | Initialize an immutable table of external codes concurrently and verify safe publication. |
| [Fork/Join](https://java-design-patterns.com/patterns/fork-join/) | Comparative experiment | 06 | Split a reconciliation file into blocks and check the total against sequential reading. |
| [Game Loop](https://java-design-patterns.com/patterns/game-loop/) | Elective study | 08 | Advance the simulator's virtual clock in ticks and reproduce the same sequence of delays. |
| [Guarded Suspension](https://java-design-patterns.com/patterns/guarded-suspension/) | Comparative experiment | 06 | Wait for an available batch with explicit condition, cancellation, and deadline. |
| [Half-Sync/Half-Async](https://java-design-patterns.com/patterns/half-sync-half-async/) | Elective study | 06 | Separate asynchronous queue reception from transactional application with a concurrency limit. |
| [Leader-Followers](https://java-design-patterns.com/patterns/leader-followers/) | Elective study | 06 | Rotate the worker waiting for the next item and measure work distribution. |
| [Lockable Object](https://java-design-patterns.com/patterns/lockable-object/) | Elective study | 06 | Protect a test accumulator in process and repeat with two instances. |
| [MapReduce](https://java-design-patterns.com/patterns/map-reduce/) | Elective study | 08 | Reduce partial sums by participant and compare cent by cent with serial reduction. |
| [Master-Worker](https://java-design-patterns.com/patterns/master-worker/) | Comparative experiment | 06 | Distribute reconciliation partitions and reassign the work of a lost worker. |
| [Monitor](https://java-design-patterns.com/patterns/monitor/) | Elective study | 06 | Wake readers when a statement page becomes available and validate the condition on waking. |
| [Object Pool](https://java-design-patterns.com/patterns/object-pool/) | Comparative experiment | 06 | Lend buffers for statement export and clear the contents on return. |
| [Pipeline](https://java-design-patterns.com/patterns/pipeline/) | Comparative experiment | 08 | Read, validate, group, and compare the partner file with the local ledger. |
| [Producer-Consumer](https://java-design-patterns.com/patterns/producer-consumer/) | Comparative experiment | 06 | Produce reconciliation discrepancies faster than they can be written and bound the channel. |
| [Promise](https://java-design-patterns.com/patterns/promise/) | Elective study | 06 | Represent an external lookup as a Task and propagate failure, cancellation, and result. |
| [Reactor](https://java-design-patterns.com/patterns/reactor/) | Elective study | 06 | Multiplex simulator connections and measure the effect of a blocking operation on the loop. |
| [Spatial Partition](https://java-design-patterns.com/patterns/spatial-partition/) | Elective study | 08 | Index fictional Pix service points on a support map and check neighbors at a cell boundary. |
| [Thread-Pool Executor](https://java-design-patterns.com/patterns/thread-pool-executor/) | Comparative experiment | 06 | Limit workers exporting receipts and measure saturation and queue time. |
| [Thread-Specific Storage](https://java-design-patterns.com/patterns/thread-specific-storage/) | Elective study | 06 | Compare per-thread data with per-operation context in concurrent asynchronous lookups. |
| [Update Method](https://java-design-patterns.com/patterns/update-method/) | Elective study | 08 | Update simulated entities once per tick and verify independence from entity order. |

## Composition, language, and testing (39)

| Entry | Priority | Module | Proposed application |
| --- | --- | --- | --- |
| [Abstract Document](https://java-design-patterns.com/patterns/abstract-document/) | Elective study | 01 | Add optional metadata to a receipt and read an older version. |
| [Acyclic Visitor](https://java-design-patterns.com/patterns/acyclic-visitor/) | Elective study | 08 | Add discrepancy analysis for a transaction subtype and test types without that visitor. |
| [Arrange/Act/Assert](https://java-design-patterns.com/patterns/arrange-act-assert/) | Comparative experiment | 10 | Name setup, injected failure, and assertion for a duplicate Pix in an xUnit fixture. |
| [Bytecode](https://java-design-patterns.com/patterns/bytecode/) | Elective study | 02 | Compile fictional limit rules into instructions and compare results with a direct interpreter. |
| [Collecting Parameter](https://java-design-patterns.com/patterns/collecting-parameter/) | Elective study | 02 | Collect every inconsistency in a reconciliation file in one pass. |
| [Collection Pipeline](https://java-design-patterns.com/patterns/collection-pipeline/) | Elective study | 08 | Filter, group, and sum transactions by account and participant with a deterministic dataset. |
| [Combinator](https://java-design-patterns.com/patterns/combinator/) | Elective study | 02 | Combine active account, positive amount, and valid recipient predicates using a truth table. |
| [Component](https://java-design-patterns.com/patterns/component/) | Elective study | 01 | Compose the simulator with replaceable clock, statement, and transport components. |
| [Curiously Recurring Template Pattern (CRTP)](https://java-design-patterns.com/patterns/curiously-recurring-template-pattern/) | Elective study | 01 | Type the fluent return of specialized Pix fixture builders and compile the consumer. |
| [Currying](https://java-design-patterns.com/patterns/currying/) | Elective study | 02 | Fix a test profile's limit and reuse the function for several amounts. |
| [Delegation](https://java-design-patterns.com/patterns/delegation/) | Elective study | 10 | Delegate normalization to the key type and test every entry point. |
| [Double Dispatch](https://java-design-patterns.com/patterns/double-dispatch/) | Elective study | 08 | Combine transaction type and analysis type and verify the selected handler. |
| [Dynamic Proxy](https://java-design-patterns.com/patterns/dynamic-proxy/) | Elective study | 03 | Instrument a participant lookup using a dynamic proxy and verify cancellation. |
| [Execute Around](https://java-design-patterns.com/patterns/execute-around/) | Elective study | 10 | Wrap resource acquisition and release around execution and throw an error midway through reconciliation. |
| [Extension Objects](https://java-design-patterns.com/patterns/extension-objects/) | Elective study | 01 | Offer receipt lookup in adapters that advertise the capability. |
| [Factory](https://java-design-patterns.com/patterns/factory/) | Elective study | 01 | Create the recipient type from the initiation mode and reject an unknown mode. |
| [Factory Kit](https://java-design-patterns.com/patterns/factory-kit/) | Elective study | 01 | Assemble simulator adapter families by profile and validate registration at startup. |
| [Filterer](https://java-design-patterns.com/patterns/filterer/) | Elective study | 02 | Filter discrepancies by date and participant while preserving the original set. |
| [Fluent Interface](https://java-design-patterns.com/patterns/fluent-interface/) | Elective study | 01 | Express a test transfer in fluent C# and check which omissions compile. |
| [Function Composition](https://java-design-patterns.com/patterns/function-composition/) | Elective study | 02 | Compose normalization, parsing, and message validation and test incomplete inputs. |
| [Intercepting Filter](https://java-design-patterns.com/patterns/intercepting-filter/) | Elective study | 11 | Chain correlation and masking and check their order in error responses. |
| [Marker Interface](https://java-design-patterns.com/patterns/marker-interface/) | Elective study | 10 | Mark messages eligible for redrive and exercise the behavior of a new message. |
| [Monad](https://java-design-patterns.com/patterns/monad/) | Elective study | 02 | Chain destination resolution and amount validation results while preserving the original error. |
| [Monostate](https://java-design-patterns.com/patterns/monostate/) | Elective study | 10 | Run two scenarios with different participant configurations in the same process. |
| [Multiton](https://java-design-patterns.com/patterns/multiton/) | Elective study | 10 | Study per-participant instances with expiration and measure registry cardinality. |
| [Mute Idiom](https://java-design-patterns.com/patterns/mute-idiom/) | Elective study | 10 | Compare failure handling in an optional notification and a financial entry. |
| [Null Object](https://java-design-patterns.com/patterns/null-object/) | Elective study | 02 | Use a neutral notifier when the optional notification channel is disabled. |
| [Object Mother](https://java-design-patterns.com/patterns/object-mother/) | Comparative experiment | 10 | Create readable fixtures for accepted, rejected, and reconciling Pix payments and verify independence. |
| [Private Class Data](https://java-design-patterns.com/patterns/private-class-data/) | Elective study | 01 | Encapsulate the reserved balance and attempt to change it outside domain operations. |
| [Property](https://java-design-patterns.com/patterns/property/) | Elective study | 01 | Add an optional receipt property and detect an incorrect name or type. |
| [Resource Acquisition Is Initialization (RAII)](https://java-design-patterns.com/patterns/resource-acquisition-is-initialization/) | Elective study | 10 | Use using/await using to close statement streaming resources after cancellation. |
| [Role Object](https://java-design-patterns.com/patterns/role-object/) | Elective study | 01 | Use the same fictional participant as payer in one Pix and recipient in the next. |
| [Servant](https://java-design-patterns.com/patterns/servant/) | Elective study | 10 | Reuse a masked identifier formatter across different receipt types. |
| [Step Builder](https://java-design-patterns.com/patterns/step-builder/) | Elective study | 01 | Require source, destination, and amount to build the intent and compile an incomplete consumer. |
| [Subclass Sandbox](https://java-design-patterns.com/patterns/subclass-sandbox/) | Elective study | 10 | Offer limited primitives for variations in simulated participant behavior. |
| [Trampoline](https://java-design-patterns.com/patterns/trampoline/) | Elective study | 10 | Traverse a long synthetic chain of reconciliation references without overflowing the stack. |
| [Twin](https://java-design-patterns.com/patterns/twin/) | Elective study | 10 | Split an experimental receipt adapter with two capabilities through composition and compare the simple alternative. |
| [Type Object](https://java-design-patterns.com/patterns/type-object/) | Elective study | 01 | Add a channel type to the supported channel registry and validate its attributes. |
| [Virtual Proxy](https://java-design-patterns.com/patterns/virtual-proxy/) | Elective study | 03 | Defer reading the full receipt until an operator opens it. |

## Presentation, sessions, and legacy (20)

| Entry | Priority | Module | Proposed application |
| --- | --- | --- | --- |
| [Bloc](https://java-design-patterns.com/patterns/bloc/) | Elective study | 11 | Reduce Pix screen events to editing, submission, and tracking states with a reproducible sequence. |
| [Business Delegate](https://java-design-patterns.com/patterns/business-delegate/) | Elective study | 03 | Delegate destination lookup in two channels to the same service and compare responses. |
| [Client Session](https://java-design-patterns.com/patterns/client-session/) | Elective study | 11 | Persist a synthetic draft on the client and revalidate fields on the server. |
| [Composite View](https://java-design-patterns.com/patterns/composite-view/) | Elective study | 11 | Compose receipt and timeline and indicate a section that is still unavailable. |
| [Flux](https://java-design-patterns.com/patterns/flux/) | Elective study | 11 | Record dashboard actions and reconstruct the visual sequence of a late response. |
| [Front Controller](https://java-design-patterns.com/patterns/front-controller/) | Elective study | 11 | Centralize portal route dispatch and test a nonexistent resource. |
| [Microservices Client-Side UI Composition](https://java-design-patterns.com/patterns/microservices-client-side-ui-composition/) | Elective study | 11 | Assemble statement and support modules on the client and stop one module during lookup. |
| [Model-View-Controller (MVC)](https://java-design-patterns.com/patterns/model-view-controller/) | Elective study | 11 | Present the receipt in two formats without duplicating the payment status rule. |
| [Model-View-Intent (MVI)](https://java-design-patterns.com/patterns/model-view-intent/) | Elective study | 11 | Replay screen refresh intents and ignore stale out-of-order responses. |
| [Model-View-Presenter (MVP)](https://java-design-patterns.com/patterns/model-view-presenter/) | Elective study | 11 | Test the reconciliation presenter with a fake view and missing-data cases. |
| [Model-View-ViewModel](https://java-design-patterns.com/patterns/model-view-viewmodel/) | Elective study | 11 | Test binding and action enablement for the draft and settled Pix. |
| [Naked Objects](https://java-design-patterns.com/patterns/naked-objects/) | Elective study | 11 | Generate an administrative screen from the object and compare exposed commands. |
| [Page Controller](https://java-design-patterns.com/patterns/page-controller/) | Elective study | 11 | Isolate the discrepancy page flow and test routes and validation. |
| [Page Object](https://java-design-patterns.com/patterns/page-object/) | Elective study | 11 | Model Pix initiation and receipt lookup actions in a Page Object and change internal selectors. |
| [Presentation Model](https://java-design-patterns.com/patterns/presentation-model/) | Elective study | 11 | Derive tracking text from a known result and lookup time. |
| [Server Session](https://java-design-patterns.com/patterns/server-session/) | Elective study | 11 | Recover the draft by session and initiate the same Pix on two devices with the same logical key. |
| [Service to Worker](https://java-design-patterns.com/patterns/service-to-worker/) | Elective study | 11 | Separate dispatch, lookup execution, and portal rendering. |
| [Session Facade](https://java-design-patterns.com/patterns/session-facade/) | Elective study | 11 | Group read operations in a support session and measure network calls. |
| [Template View](https://java-design-patterns.com/patterns/templateview/) | Elective study | 11 | Render receipts for small and large amounts using the pt-BR culture. |
| [View Helper](https://java-design-patterns.com/patterns/view-helper/) | Elective study | 11 | Extract time and BRL formatting without modifying the original data. |

## Architecture additions

| Additional topic | Practical exercise |
| --- | --- |
| Sidecar | Attach a collector in a sidecar container to the API Pod. Scale from one to two replicas and count two sidecars. Restart a collector, keep the Pix traceable through the ledger, and measure telemetry gaps. |
| Transactional inbox | Consume the same eventId in parallel. Commit both per-consumer uniqueness and the local entry in one SQL transaction. |
| Dead-letter and redrive | Isolate an incompatible message, reprocess it after correction, preserve identity, and check the Pix state sequence. |
| HTTP command idempotency | Use client and operation scope, a stable key, and a content hash. Repeat identical or divergent content and document the retention window. |
| Fencing | Give leadership to another reconciler after lease expiry and submit a delayed write with an old token. |
| Event contract evolution | Test a new producer with an older consumer and replay the old schema, preserving identity and meaning. |

[Sidecar in Kubernetes](https://kubernetes.io/docs/concepts/workloads/pods/sidecar-containers/)
