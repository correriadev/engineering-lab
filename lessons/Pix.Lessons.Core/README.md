# Pix lessons — modules 01 to 05

The [index](catalog.json) links each of the 91 patterns to the exercise, counterexample and xUnit method that compares results. Open the test project in Test Explorer, find the `testMethod` value and run the case. Defective variants sit next to the assertion demonstrating their effect.

| Module | Experiment |
|---|---|
| 01 · Initiation | Reuse a Builder and observe the first payment. In Step Builder, the test compiles a valid client and another with a missing step, and checks the C# diagnostic. |
| 02 · Balance and limits | Test the same limit in cents using rules, an interpreter and bytecode. In Transaction Script, demonstrate the effect of two partial returns that would exceed the original amount. |
| 03 · Participant | Exercise stubs, protocol adaptation and correlation of interleaved requests. The Gateway example simulates a write followed by timeout. |
| 04 · Persistence | Open independent temporary SQLite databases per test. Two connections reproduce concurrent reads of the same version. Mapping demonstrations execute SQL inside the fixture to show the difference between the schemas. |
| 05 · Events | Interrupt recording before the polling checkpoint, reopen the connection and count effects. Also test redelivery, projection delay, cancellation of a wait and the settlement saga. |

Process examples use controlled time, state and delivery to reproduce the sequence of interest. The sample's distributed suite exercises real processes and broker. Cost tests count reads or deserializations in a fixed dataset, and extensibility tests exercise concrete changes to component APIs.
