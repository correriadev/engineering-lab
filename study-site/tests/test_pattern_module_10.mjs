import assert from 'node:assert/strict';
import {existsSync} from 'node:fs';
import {test} from 'node:test';
import {resolve} from 'node:path';
import {pathToFileURL} from 'node:url';

const lessonPath = 'lessons/module-10.js';
const simulationPath = 'simulation.js';
const cases = [
  {
    "slug": "arrange-act-assert",
    "action": "Arrange a funded account and send the same payment intent twice.",
    "counterexample": "An unrelated network fault stops the second request first, masking the duplicate-handling defect.",
    "reference": "The test exercises the duplicate path itself and observes 2,000 cents available after one effect."
  },
  {
    "slug": "clean-architecture",
    "action": "Apply the same reservation with and without a healthy transport.",
    "counterexample": "Coupling the rule to transport fields prevents the reservation from being evaluated independently.",
    "reference": "The domain evaluates the amount and preserves the 2,000-cent outcome without a transport dependency."
  },
  {
    "slug": "delegation",
    "action": "Normalize equivalent instant payment keys from two entry points.",
    "counterexample": "Copied adapters normalize the keys differently.",
    "reference": "Both entry points produce the same normalized key value."
  },
  {
    "slug": "dependency-injection",
    "action": "Use a deterministic clock and fixture repository to reserve 8,000 cents.",
    "counterexample": "Constructing the dependencies internally fails to find the fixture account.",
    "reference": "The injected dependencies yield 2,000 cents available at tick 7."
  },
  {
    "slug": "execute-around",
    "action": "Throw a format error while processing a statement resource.",
    "counterexample": "Manual cleanup after the parsing step is skipped.",
    "reference": "The resource is released and the format error still propagates."
  },
  {
    "slug": "hexagonal-architecture",
    "action": "Read one settlement through the in-memory port and the HTTP adapter.",
    "counterexample": "A literal partner-JSON dependency breaks when the payload shape changes.",
    "reference": "Both adapters return settled through the application port."
  },
  {
    "slug": "layered-architecture",
    "action": "Render the balance twice through the same page flow.",
    "counterexample": "The rendering path writes directly to the table and changes the visible balance to 9,900 cents.",
    "reference": "A read-only service renders 10,000 cents without mutating the source."
  },
  {
    "slug": "marker-interface",
    "action": "Redeliver a marked message for the same payment.",
    "counterexample": "The marker alone applies the effect twice.",
    "reference": "The consumer's identity check applies one effect."
  },
  {
    "slug": "monolithic-architecture",
    "action": "Run initiation and display in the same host, then attempt another reservation.",
    "counterexample": "Sharing writable tables directly can produce a negative balance.",
    "reference": "Modules call the authoritative owner, which reports 2,000 cents and rejects overspending."
  },
  {
    "slug": "monostate",
    "action": "Configure two participants independently in the same process.",
    "counterexample": "Setting the second participant also changes the first instance's address.",
    "reference": "Each participant keeps its own address."
  },
  {
    "slug": "multiton",
    "action": "Read the same client's instance across expiry and introduce additional participant IDs.",
    "counterexample": "An eternal registry retains all 44 entries in the fixture.",
    "reference": "The reusable entry is renewed at expiry and the live registry stays at five entries."
  },
  {
    "slug": "mute-idiom",
    "action": "Fail an optional notification and a financial persistence operation.",
    "counterexample": "Swallowing the persistence exception falsely reports a successful commit.",
    "reference": "The optional failure is handled locally and the financial error propagates."
  },
  {
    "slug": "object-mother",
    "action": "Create two fixture payments and reserve funds in the first fixture.",
    "counterexample": "Sharing a mutable account makes the second scenario observe 2,000 cents.",
    "reference": "Independent fixtures leave the second account at 10,000 cents."
  },
  {
    "slug": "onion-architecture",
    "action": "Run the reservation after replacing the outer repository with a test double.",
    "counterexample": "The inner contract requires a persistence-specific type.",
    "reference": "The core accepts the domain contract and leaves 2,000 cents in the fixture."
  },
  {
    "slug": "resource-acquisition-is-initialization",
    "action": "Cancel a statement stream while holding its reader resource.",
    "counterexample": "The abandoned reader remains open.",
    "reference": "Scoped disposal releases the reader while cancellation propagates."
  },
  {
    "slug": "servant",
    "action": "Render two receipt identifiers through a shared formatter.",
    "counterexample": "An ownerless helper mutates the account while formatting.",
    "reference": "Both identifiers are masked without changing the balance."
  },
  {
    "slug": "service-layer",
    "action": "Reuse an initiation key with a changed amount, then read the account.",
    "counterexample": "Putting transactional work in a query changes the balance to 1,950 cents.",
    "reference": "The initiation rejects the changed payload and the query returns 2,000 cents without a debit."
  },
  {
    "slug": "service-locator",
    "action": "Resolve a balance service before and after configuring the dependency.",
    "counterexample": "The missing registration is discovered at runtime during lookup.",
    "reference": "Constructor composition supplies the dependency and the fixture returns 2,000 cents."
  },
  {
    "slug": "singleton",
    "action": "Restart a host after recording a processed payment identity.",
    "counterexample": "An in-memory singleton loses its history and admits the payment again.",
    "reference": "The singleton is used for immutable status codes, which remain stable independently of host history."
  },
  {
    "slug": "subclass-sandbox",
    "action": "Simulate a participant response at and above the acceptance limit.",
    "counterexample": "Unrestricted subclass behavior writes directly to the PSP ledger.",
    "reference": "Limited operations return settled and rejected responses while the PSP balance stays intact."
  },
  {
    "slug": "trampoline",
    "action": "Traverse the long reference chain and then add a cycle.",
    "counterexample": "A bounded demonstration of direct recursion stops without reaching the end.",
    "reference": "The traversal visits 20,001 positions on the valid chain and detects the cycle."
  },
  {
    "slug": "twin",
    "action": "Change a receipt's status after creating the two complementary capabilities.",
    "counterexample": "The disconnected export still reads accepted.",
    "reference": "The export sees the shared updated status settled."
  }
];

async function load(path) {
  const filename = resolve(path);
  assert.ok(existsSync(filename), `missing production behavior: ${path}`);
  return import(pathToFileURL(filename));
}

function assertOutcomes(snapshot, counterexample, reference, slug) {
  for (const [name, expected] of [['counterexample', counterexample], ['reference', reference]]) {
    const branch = snapshot.branches[name];
    assert.equal(branch.result, expected, `${slug} ${name} result`);
    assert.ok(branch.frameCount >= 2, `${slug} ${name} must show at least two graph frames`);
  }
}

test('module 10 exposes one runnable experiment for each mapped pattern', async () => {
  const {lessons} = await load(lessonPath);
  const {createComparison} = await load(simulationPath);
  assert.ok(lessons && typeof lessons === 'object', 'module 10 must export lessons');
  assert.equal(typeof createComparison, 'function');
  for (const {slug} of cases) {
    assert.ok(Object.hasOwn(lessons, slug), `${slug} lesson is missing`);
  }
  assert.deepEqual(Object.keys(lessons).sort(), cases.map(({slug}) => slug).sort());

  for (const {slug, action, counterexample, reference} of cases) {
    const experiments = lessons[slug].experiments;
    assert.ok(Array.isArray(experiments), `${slug} experiments must be an array`);
    assert.equal(experiments.length, 1, `${slug} must have one experiment`);
    const experiment = experiments[0];
    assert.equal(experiment.action, action, `${slug} action`);
    const comparison = createComparison(experiment, {wait: async () => {}});
    const initial = comparison.snapshot();

    await comparison.applyAction();
    assertOutcomes(comparison.snapshot(), counterexample, reference, slug);
    comparison.reset();
    assert.deepEqual(comparison.snapshot(), initial, `${slug} reset state`);
    await comparison.applyAction();
    assertOutcomes(comparison.snapshot(), counterexample, reference, slug);
  }
});
