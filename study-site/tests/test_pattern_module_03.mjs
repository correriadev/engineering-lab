import assert from 'node:assert/strict';
import {existsSync} from 'node:fs';
import {test} from 'node:test';
import {resolve} from 'node:path';
import {pathToFileURL} from 'node:url';

const lessonPath = 'lessons/module-03.js';
const simulationPath = 'simulation.js';
const cases = [
  ["adapter", "Feed a new or unrecognized participant code to both mappings.", "The default branch treats the code as settled.", "The boundary preserves a non-settled result for an unrecognized code."],
  ["anti-corruption-layer", "Translate equivalent results from two participant protocols.", "Passing the external vocabulary directly into the domain gives a different outcome.", "Both inputs become the same internal result."],
  ["business-delegate", "Update the destination for a payment key from B to C and resolve it in the app and portal.", "The copied portal directory still returns B.", "Both channels resolve C through the same delegate."],
  ["context-object", "Interleave lookups with correlation IDs trace-a and trace-b.", "The later write to shared context changes both observed IDs to trace-b.", "Each lookup retains its own correlation ID."],
  ["data-transfer-object", "Serialize a row containing a synthetic private key for a payment lookup.", "Serializing the entire row includes the private key.", "The response contains only the agreed identity and cents fields."],
  ["dynamic-proxy", "Cancel an instrumented participant lookup.", "Suppression returns a settled result after cancellation.", "The proxy records the lookup and propagates cancellation."],
  ["facade", "Look up a settled payment whose receipt is unavailable.", "The response fabricates a receipt.", "The result reports a settled payment with the receipt unavailable."],
  ["gateway", "Retry an 8,000-cent instruction after the response is lost after settlement.", "Retrying with a new identity creates another result and totals 16,000 cents.", "Reusing E1 resolves the original settlement and keeps one instruction."],
  ["proxy", "Look up two different receipts, repeat an authorized read and try a forbidden read.", "A global cache key mixes the two receipts.", "Authorized repeats use the cache, different receipts remain distinct and the forbidden read is rejected."],
  ["separated-interface", "Connect another lookup adapter to the same consumer.", "A simulator-specific parameter rejects the independent adapter.", "Both implementations satisfy the consumer's lookup contract."],
  ["service-stub", "Return a timeout, a rejection and a payload missing required settlement information.", "A self-consistent stub can treat the malformed payload as an accepted fixture.", "The independent contract reader rejects the malformed payload and controlled failures stay distinguishable."],
  ["tolerant-reader", "Read an envelope with an extra field and another envelope missing its identity.", "A permissive reader returns a settled status even when the identity is absent.", "The added field is accepted and the missing identity is rejected."],
  ["virtual-proxy", "List the receipt page and open the same receipt twice.", "Listing eagerly produces 101 reads in the lesson fixture.", "Listing triggers zero reads and both opens share one receipt read."]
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

test('module 03 exposes one runnable experiment for each mapped pattern', async () => {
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
