import assert from 'node:assert/strict';
import {existsSync} from 'node:fs';
import {test} from 'node:test';
import {resolve} from 'node:path';
import {pathToFileURL} from 'node:url';

const lessonPath = 'lessons/module-07.js';
const simulationPath = 'simulation.js';
const cases = [
  ["backpressure", "Fill a one-slot channel and pause the consumer.", "The unchecked importer accumulates the entire 1,000-row workload.", "The next producer waits and resumes when the consumer frees a slot."],
  ["circuit-breaker", "Fail a partner lookup, retry before the cooldown, then advance five ticks and probe.", "Repeated calls reach the failing partner during cooldown.", "The open circuit suppresses the repeat and a successful probe restores service."],
  ["fallback", "Make the participant unavailable after a pending observation.", "A default response changes the payment to settled.", "The cached pending status is shown with its original time and source."],
  ["fanout-fanin", "Complete source A but make source B unavailable in the same closing.", "The partial subtotal is presented as a complete closing.", "The result displays the 8,000-cent subtotal and identifies source B as missing."],
  ["microservices-bulkhead", "Hold five exports during the same burst of eight payment queries and then drain.", "Shared capacity completes no payment queries during congestion and shows backlog and rejections.", "Isolated capacity lets at least one payment query finish while exports are held. Admitted work completes after release."],
  ["microservices-load-shedding", "Saturate the optional export lane and submit another job.", "Dropping the oldest task discards work that was accepted.", "Excess work is rejected at admission and the accepted item completes."],
  ["queue-based-load-leveling", "Queue two receipts, process one and restart the consumer.", "The volatile queue loses the waiting receipt.", "Reopening the spool preserves the second receipt."],
  ["rate-limiting-pattern", "Call clients A and B inside the same window and advance to its boundary.", "A is able to consume the window shared with B.", "Client B has its own budget and client A becomes eligible again at tick 10."],
  ["retry", "Retry a lookup after commit and inject cancellation into a later in-flight attempt.", "A new identity on every attempt creates two logical effects.", "Two attempts retain one identity, and a cancellation prevents another attempt."],
  ["throttling", "Queue two exports and perform a payment query between processing ticks.", "Running exports without pacing delays the payment query until both finish.", "One export runs before the payment query and one runs afterward."]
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

test('module 07 exposes one runnable experiment for each mapped pattern', async () => {
  const {lessons} = await load(lessonPath);
  const {createComparison} = await load(simulationPath);
  assert.ok(lessons && typeof lessons === 'object', 'module 07 must export lessons');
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
