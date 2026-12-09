import assert from 'node:assert/strict';
import {existsSync} from 'node:fs';
import {test} from 'node:test';
import {resolve} from 'node:path';
import {pathToFileURL} from 'node:url';

const lessonPath = 'lessons/module-08.js';
const simulationPath = 'simulation.js';
const cases = [
  {
    "slug": "acyclic-visitor",
    "action": "Add a refund-only audit to the same mixed movement list.",
    "counterexample": "A mandatory visitor containing a credit operation cannot use the refund-only visitor.",
    "reference": "The optional audit handles the supported refund and skips the unsupported credit."
  },
  {
    "slug": "collection-pipeline",
    "action": "Aggregate two same-amount payments and an offsetting return.",
    "counterexample": "Deduplicating by amount drops a valid payment and reports 6,000 cents.",
    "reference": "Grouping by identity preserves both payments and totals 14,000 cents."
  },
  {
    "slug": "composite",
    "action": "Add a reconciliation sub-batch to a report that already contains it.",
    "counterexample": "Traversing the duplicate sub-batch reports 14,000 cents.",
    "reference": "The aggregate's identity rule counts eligible movements once and closes at 6,000 cents."
  },
  {
    "slug": "data-locality",
    "action": "Sum the same known dataset through contiguous and linked representations.",
    "counterexample": "Omitting the final record produces a different sum and invalidates comparison.",
    "reference": "Both layouts consume identical inputs and return 5,000,050,000 cents."
  },
  {
    "slug": "dirty-flag",
    "action": "Read a statement total, then apply a 2,000-cent refund.",
    "counterexample": "Missing invalidation leaves the old 8,000-cent total visible.",
    "reference": "The next read recomputes the total to 6,000 cents."
  },
  {
    "slug": "double-buffer",
    "action": "Read a dashboard while a second closing image is prepared.",
    "counterexample": "A partial update exposes version 2 with the old 8,000-cent amount.",
    "reference": "A read returns the complete old image or the complete new 16,000-cent image."
  },
  {
    "slug": "double-dispatch",
    "action": "Apply net and gross analysis to the same refund.",
    "counterexample": "Generic dispatch loses the refund's sign in the net analysis.",
    "reference": "Net returns minus 2,000 cents and gross returns 2,000 cents."
  },
  {
    "slug": "flyweight",
    "action": "Share participant metadata across a debit and a refund.",
    "counterexample": "Keying the whole transaction only by institution loses an individual amount.",
    "reference": "Both movements share immutable institution metadata and preserve their separate 8,000- and 2,000-cent amounts."
  },
  {
    "slug": "game-loop",
    "action": "Advance two virtual ticks then a third and compare using different wall times.",
    "counterexample": "The wall-clock fixture changes according to the machine time instead of the input ticks.",
    "reference": "The virtual fixture stays pending for two ticks and settles on the third."
  },
  {
    "slug": "iterator",
    "action": "Page through a bounded statement window while inserting another row.",
    "counterexample": "An offset over the changing order produces a different page.",
    "reference": "The stable window yields rows 2 and 3, then row 4, without repetition."
  },
  {
    "slug": "map-reduce",
    "action": "Place a redelivery in a different partition and reduce the same payment set.",
    "counterexample": "Deduplicating only within each part reports 22,000 cents.",
    "reference": "Global identity deduplication reports 14,000 cents."
  },
  {
    "slug": "pipeline",
    "action": "Process a file with a malformed final row after two valid rows.",
    "counterexample": "Incremental publication emits partial totals of 8,000 and 6,000 cents.",
    "reference": "The malformed file reports an error and publishes no closing."
  },
  {
    "slug": "spatial-partition",
    "action": "Search around a point close to the cell boundary.",
    "counterexample": "Scanning only the current cell loses the nearby east location.",
    "reference": "The range includes neighboring cells and returns the east location."
  },
  {
    "slug": "update-method",
    "action": "Reverse the entity list and advance a single tick.",
    "counterexample": "Using list position changes which entity is updated.",
    "reference": "The due entity remains entity 2 in either order."
  },
  {
    "slug": "visitor",
    "action": "Compute the net closing for a list containing credits and refunds.",
    "counterexample": "A credit-only calculation omits refunds and reports 16,000 cents.",
    "reference": "The movement-specific operations report 14,000 cents."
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

test('module 08 exposes one runnable experiment for each mapped pattern', async () => {
  const {lessons} = await load(lessonPath);
  const {createComparison} = await load(simulationPath);
  assert.ok(lessons && typeof lessons === 'object', 'module 08 must export lessons');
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
