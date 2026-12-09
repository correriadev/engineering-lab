import assert from 'node:assert/strict';
import {existsSync} from 'node:fs';
import {test} from 'node:test';
import {resolve} from 'node:path';
import {pathToFileURL} from 'node:url';

const lessonPath = 'lessons/module-04.js';
const simulationPath = 'simulation.js';
const cases = [
  [
    "composite-entity",
    "Interrupt the aggregate save after inserting the header.",
    "Separate commits leave a payment header without its hold.",
    "The failed write leaves no header or hold and an orphan hold is rejected."
  ],
  [
    "dao-factory",
    "Mix a payment writer from one profile with hold storage from another.",
    "The hold write fails because the payment exists only in the other profile.",
    "Compatible writers share the transaction profile and persist one outbox record."
  ],
  [
    "data-access-object",
    "Query a party with a valid limit and then an invalid negative limit.",
    "The presence of a matching unconfirmed payment is mistaken for settlement eligibility.",
    "The bounded query reads the intended row, rejects the negative limit and produces no debit."
  ],
  [
    "data-mapper",
    "Store and reload an 8,000-cent payment with its identity and version.",
    "An amount converted to whole BRL and reused as cents becomes 80 instead of 8,000.",
    "The mapped aggregate preserves the original identity, amount and version."
  ],
  [
    "identity-map",
    "Read the same identity twice, update it and start another unit of work.",
    "Reusing the first map across scopes exposes version 1 after the update.",
    "Reads inside one scope share identity and the new scope sees version 2."
  ],
  [
    "lazy-loading",
    "List one hundred rows and open one row's details.",
    "Eager iteration adds one query per row to the requested read.",
    "Listing triggers no detail queries and opening adds one."
  ],
  [
    "metadata-mapping",
    "Read rows written before and after renaming the external identifier column.",
    "Reading only one column hides a previously stored identifier.",
    "The mapping recovers both E1 and E2."
  ],
  [
    "optimistic-offline-lock",
    "Submit the second of two writes based on the original 10,000-cent balance.",
    "An unchecked stale write overwrites available funds with 5,000 cents.",
    "The first reservation advances the version and preserves 2,000 cents. The stale write is rejected."
  ],
  [
    "repository",
    "Attempt a negative reservation through the aggregate boundary and then compare a direct write.",
    "The direct write bypasses the rule and inflates available funds to 18,000 cents.",
    "The repository rejects the negative reservation."
  ],
  [
    "serialized-entity",
    "Reopen a snapshot written before introducing a new version and after renaming a CLR type.",
    "Persisted runtime identity cannot resolve the renamed type.",
    "The explicit snapshot reader loads both formats and gives the legacy snapshot version 0."
  ],
  [
    "serialized-lob",
    "Find one payment discrepancy among the serialized envelopes.",
    "Searching the blob-only data parses 75 documents.",
    "The index locates P36 and agrees with the scan."
  ],
  [
    "single-table-inheritance",
    "Insert a payment carrying a refund-only original reference.",
    "A loose table accepts the impossible hybrid row.",
    "The discriminator constraint rejects the row."
  ],
  [
    "table-inheritance",
    "Read a return through the common table and insert a return without a parent.",
    "The loose return table retains an orphan.",
    "The join returns the correct amount and the foreign key rejects the orphan."
  ],
  [
    "table-module",
    "Reconcile a batch containing two participants on the same date.",
    "The date-only update marks both participants and sums 10 cents.",
    "The participant-scoped update sums 5 cents."
  ],
  [
    "unit-of-work",
    "Abort a reservation before the transaction commits and retry it.",
    "Separate commits can leave a hold with no outbox row.",
    "Aborting leaves no hold. A retry persists one consistent hold-and-outbox pair."
  ],
  [
    "version-number",
    "Apply projection message v2 and then older v1.",
    "Arrival order replaces the value with the stale zero balance.",
    "The version gate keeps the newer 8,000-cent value."
  ],
  [
    "write-ahead-log",
    "Interrupt a write after logging it and recover twice.",
    "A volatile record disappears on restart.",
    "Reopening the journal recovers the same 8,000-cent amount on both reads."
  ]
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

test('module 04 exposes one runnable experiment for each mapped pattern', async () => {
  const {lessons} = await load(lessonPath);
  const {createComparison} = await load(simulationPath);
  assert.ok(lessons && typeof lessons === 'object', 'module 03 must export lessons');
  assert.equal(typeof createComparison, 'function');
  for (const [slug, , , ] of cases) {
    assert.ok(Object.hasOwn(lessons, slug), `${slug} lesson is missing`);
  }
  assert.deepEqual(Object.keys(lessons).sort(), cases.map(([slug]) => slug).sort());

  for (const [slug, action, counterexample, reference] of cases) {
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
