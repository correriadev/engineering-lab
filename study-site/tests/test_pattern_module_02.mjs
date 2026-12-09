import assert from 'node:assert/strict';
import {existsSync} from 'node:fs';
import {test} from 'node:test';
import {resolve} from 'node:path';
import {pathToFileURL} from 'node:url';

const lessonPath = 'lessons/module-02.js';
const simulationPath = 'simulation.js';
const cases = [
  [
    "bytecode",
    "Evaluate a compiled policy and then introduce an unknown instruction.",
    "The permissive interpreter treats the unknown instruction as approval.",
    "Valid compiled rules agree with direct evaluation. The unknown instruction is rejected."
  ],
  [
    "chain-of-responsibility",
    "Check 8,000 cents and then 8,001 cents against the balance and limit chain.",
    "The chain without the limit check approves 8,001 cents.",
    "The limit boundary passes and the amount above it reports the limit rejection."
  ],
  [
    "collecting-parameter",
    "Scan two payments with invalid amount or destination fields.",
    "Keeping only distinct field names loses which payment owns each error.",
    "The report preserves all three payment-and-field pairs."
  ],
  [
    "combinator",
    "Evaluate an inactive account whose remaining inputs are valid.",
    "An OR composition allows the inactive request.",
    "The composed AND policy rejects the request and matches the complete truth table."
  ],
  [
    "currying",
    "Apply the same payment to two configured amount limits.",
    "A shared mutable limit changes the earlier policy after reconfiguration.",
    "Each partially applied policy keeps its own limit and returns its own result."
  ],
  [
    "decorator",
    "Run one lookup with a transient first failure and a successful retry.",
    "Counting only the logical operation reports one attempt.",
    "The telemetry around each transport call reports two attempts."
  ],
  [
    "domain-model",
    "Reserve and confirm a payment, then try to release an already consumed hold.",
    "An unrestricted balance write can violate conservation.",
    "The invalid release is rejected. The available, held and debited amounts remain 4,000, 0 and 6,000 cents."
  ],
  [
    "filterer",
    "Filter the same discrepancy list by participant and then by date.",
    "Filtering shared data removes a row needed by the date query.",
    "Both independently filtered views return their expected row and preserve the input."
  ],
  [
    "function-composition",
    "Parse a padded 8,000-cent input and an empty input.",
    "An incorrect normalization changes 8,000 cents to 80 cents.",
    "The padded amount remains 8,000 cents and the empty input is rejected."
  ],
  [
    "interpreter",
    "Evaluate the same amount with and without explicit parentheses.",
    "Left-to-right evaluation loses the intended precedence.",
    "The two grammar expressions return their distinct true and false results."
  ],
  [
    "monad",
    "Resolve an unknown destination before attempting to debit.",
    "A default account receives an unintended credit.",
    "The destination error survives the chain and no debit is attempted."
  ],
  [
    "notification",
    "Submit an inactive request with a missing destination.",
    "Reservation occurs before validation and only the first error appears.",
    "Both validation errors are shown and 10,000 cents remain available."
  ],
  [
    "null-object",
    "Disable optional notification while the settlement outcome is unknown.",
    "A fake successful settlement consumes the 8,000-cent hold.",
    "The neutral notifier has no effect on the hold."
  ],
  [
    "rule-engine",
    "Recheck the same payment after switching from policy version 1 to version 2.",
    "Current rules give the old decision the wrong explanation.",
    "Replay reproduces version 1's approval while version 2 rejects the same payment."
  ],
  [
    "special-case",
    "Drop the participant response after reserving 8,000 cents.",
    "Defaulting the missing response to rejection releases the reservation.",
    "An explicit unknown outcome keeps the hold and leaves 2,000 cents available."
  ],
  [
    "specification",
    "Validate the same request at the 8,000-cent boundary in both callers.",
    "A copied strict less-than check rejects the boundary.",
    "The shared specification agrees with the expected inclusive boundary."
  ],
  [
    "strategy",
    "Switch the decision policy from business day to holiday for the same payment.",
    "Channel-local policy logic disagrees for the holiday.",
    "Changing the policy changes the decision through the same input contract."
  ],
  [
    "template-method",
    "Import equivalent CSV and pipe records, then submit a malformed pipe record.",
    "The unchecked variant imports a record with a zero amount.",
    "Both valid formats produce the same result and the malformed batch is rejected."
  ],
  [
    "transaction-script",
    "Settle an 8,000-cent payment and request returns of 6,000 and 4,000 cents.",
    "Separate return logic accepts 10,000 cents in total.",
    "The first return succeeds and the second is rejected because cumulative returns would exceed the settlement."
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

test('module 02 exposes one runnable experiment for each mapped pattern', async () => {
  const {lessons} = await load(lessonPath);
  const {createComparison} = await load(simulationPath);
  assert.ok(lessons && typeof lessons === 'object', 'module 02 must export lessons');
  assert.equal(typeof createComparison, 'function');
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
