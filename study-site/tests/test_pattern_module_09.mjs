import assert from 'node:assert/strict';
import {existsSync} from 'node:fs';
import {test} from 'node:test';
import {resolve} from 'node:path';
import {pathToFileURL} from 'node:url';

const lessonPath = 'lessons/module-09.js';
const simulationPath = 'simulation.js';
const cases = [
  {
    "slug": "ambassador",
    "action": "Retry a temporarily unavailable partner through the client and its outbound proxy.",
    "counterexample": "A fresh proxy budget on every client retry makes six deliveries.",
    "reference": "The shared attempt budget caps the same experiment at two deliveries."
  },
  {
    "slug": "caching",
    "action": "Read a cached balance, debit the account, then decide an 8,000-cent request and expire the cache.",
    "counterexample": "The stale 10,000-cent value would authorize funds that are no longer available.",
    "reference": "Authorization uses the authoritative balance and the refreshed read observes 2,000 cents."
  },
  {
    "slug": "feature-toggle",
    "action": "Change rollout from zero to full while P1 is in flight and start P2.",
    "counterexample": "Recomputing the route switches P1 to the new cohort mid-operation.",
    "reference": "P1 keeps its original route and P2 uses the new one."
  },
  {
    "slug": "health-check",
    "action": "Disable the broker while the API can still persist accepted work.",
    "counterexample": "Treating delivery readiness as liveness restarts a healthy API.",
    "reference": "The API stays alive and ready to accept, while delivery readiness is false."
  },
  {
    "slug": "leader-election",
    "action": "Transfer leadership after lease expiry and let the old leader try to write.",
    "counterexample": "The old writer overwrites the cursor with 4.",
    "reference": "The current lease writes cursor 42 and storage rejects the stale token."
  },
  {
    "slug": "microservices-api-gateway",
    "action": "Forward and retry the same initiation request through the gateway.",
    "counterexample": "Rebuilding the request changes the idempotency key.",
    "reference": "The gateway retains the request body, query, correlation and idempotency key."
  },
  {
    "slug": "microservices-distributed-tracing",
    "action": "Consume the same published event twice.",
    "counterexample": "An orphan consumer has an unrelated trace and cannot be tied to publication.",
    "reference": "Both deliveries share the publication trace and parent but use distinct consumer spans."
  },
  {
    "slug": "microservices-log-aggregation",
    "action": "Correlate interleaved log entries with identical timestamps.",
    "counterexample": "Grouping only by tick mixes three entries from different payments.",
    "reference": "Filtering by P1 reconstructs the API and worker timeline."
  },
  {
    "slug": "microservices-self-registration",
    "action": "Advance the clock until worker A's registration expires.",
    "counterexample": "A directory without expiry keeps routing to A.",
    "reference": "Only worker B remains eligible."
  },
  {
    "slug": "registry",
    "action": "Register the same adapter key twice and then look up a missing key.",
    "counterexample": "Last-write-wins silently selects the second adapter.",
    "reference": "Duplicate and unknown keys report errors, and the original adapter remains registered."
  },
  {
    "slug": "sharding",
    "action": "Partition the same twenty equal-value payments.",
    "counterexample": "An amount-based key concentrates the payments in one partition.",
    "reference": "Account-based placement uses the four-partition fixture and preserves the total of 160,000 cents."
  },
  {
    "slug": "strangler",
    "action": "Shadow a receipt read during migration and compare disagreeing projections.",
    "counterexample": "Duplicating writes moves the source balance twice, to 1,800 cents.",
    "reference": "The authoritative read still returns 2,000 cents and records the mismatch."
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

test('module 09 exposes one runnable experiment for each mapped pattern', async () => {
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
