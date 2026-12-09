import assert from 'node:assert/strict';
import {existsSync} from 'node:fs';
import {test} from 'node:test';
import {resolve} from 'node:path';
import {pathToFileURL} from 'node:url';

const simulationPath = 'simulation.js';
const lessonPath = 'lessons/module-05.js';

async function loadModule(path) {
  const filename = resolve(path);
  assert.ok(existsSync(filename), `missing production behavior: ${path}`);
  return import(pathToFileURL(filename));
}

async function loadComparisonFactory() {
  const {createComparison} = await loadModule(simulationPath);
  assert.equal(typeof createComparison, 'function', 'simulation must export createComparison');
  return createComparison;
}

async function loadExperiments() {
  const {lessons} = await loadModule(lessonPath);
  assert.ok(lessons?.observer, 'module 05 must export lessons.observer');
  const experiments = lessons.observer.experiments;
  assert.ok(Array.isArray(experiments), 'Observer experiments must be an array');
  assert.deepEqual(
    experiments.map(experiment => experiment.id),
    ['notification-channels', 'settlement-failure']
  );
  return experiments;
}

function assertExperimentShape(experiment) {
  assert.equal(typeof experiment.title, 'string');
  assert.ok(Object.hasOwn(experiment, 'action'));
  assert.ok(Array.isArray(experiment.controls));
  assert.equal(typeof experiment.initial.result, 'string');
  const serialized = JSON.stringify(experiment.initial.state);
  assert.notEqual(serialized, undefined, 'initial state must be JSON-safe');
  assert.deepEqual(JSON.parse(serialized), experiment.initial.state);
  assert.deepEqual(Object.keys(experiment.branches).sort(), ['counterexample', 'reference']);

  for (const branch of Object.values(experiment.branches)) {
    assert.ok(Array.isArray(branch.nodes));
    assert.ok(Array.isArray(branch.edges));
    assert.equal(typeof branch.run, 'function');
    assert.ok(branch.nodes.every(node => typeof node.id === 'string' && typeof node.label === 'string'));
    assert.ok(branch.edges.every(edge => typeof edge.from === 'string' && typeof edge.to === 'string'));
  }
}

function assertSnapshot(snapshot) {
  assert.equal(typeof snapshot.busy, 'boolean');
  for (const branch of Object.values(snapshot.branches)) {
    assert.ok(branch.state && typeof branch.state === 'object');
    assert.ok(Array.isArray(branch.active));
    assert.equal(typeof branch.result, 'string');
  }
}

function withObservedRuns(experiment, calls) {
  return {
    ...experiment,
    branches: Object.fromEntries(Object.entries(experiment.branches).map(([name, branch]) => [name, {
      ...branch,
      run(state, input) {
        calls.push({name, state, input});
        return branch.run(state, input);
      }
    }]))
  };
}

test('module 05 defines the channel switch and settlement failure fixtures', async () => {
  const [channels, settlement] = await loadExperiments();
  assertExperimentShape(channels);
  assertExperimentShape(settlement);

  assert.deepEqual(channels.controls.map(({id, initial}) => [id, initial]), [
    ['email', true], ['sms', true], ['push', false]
  ]);
  assert.deepEqual(channels.initial.state, {recipients: []});
  assert.equal(settlement.controls.find(control => control.id === 'failOptional')?.initial, false);
  assert.equal(settlement.initial.state.availableCents, 10000);
  assert.deepEqual(settlement.initial.state.failures, []);
});

test('comparison copies snapshots, applies defaults, resets, and supports an empty recipient set', async () => {
  const [channels] = await loadExperiments();
  const createComparison = await loadComparisonFactory();
  let waits = 0;
  let changes = 0;
  const comparison = createComparison(channels, {
    wait: async () => { waits += 1; },
    onChange: () => { changes += 1; }
  });

  assertSnapshot(comparison.snapshot());
  assert.equal(await comparison.applyAction(), true, 'default action values must be available');
  let snapshot = comparison.snapshot();
  assert.deepEqual(snapshot.branches.counterexample.state.recipients, ['Email', 'SMS']);
  assert.deepEqual(snapshot.branches.reference.state.recipients, ['Email', 'SMS']);
  assert.ok(waits > 0);
  assert.ok(changes > 0);

  comparison.reset();
  assert.deepEqual(comparison.snapshot().branches.reference.state, channels.initial.state);
  assert.equal(await comparison.applyAction({email: true, sms: false, push: true}), true);
  snapshot = comparison.snapshot();
  assert.deepEqual(snapshot.branches.counterexample.state.recipients, ['Email', 'SMS']);
  assert.deepEqual(snapshot.branches.reference.state.recipients, ['Email', 'Push']);
  snapshot.branches.reference.state.recipients.push('Tampered');
  snapshot.branches.reference.active.push('Tampered');
  snapshot.branches.reference.result = 'Tampered';
  assert.deepEqual(comparison.snapshot().branches.reference.state.recipients, ['Email', 'Push']);

  comparison.reset();
  assert.equal(comparison.snapshot().busy, false);
  assert.deepEqual(comparison.snapshot().branches.reference.state, channels.initial.state);
  assert.equal(await comparison.applyAction(), true, 'reset must allow the same action again');
  assert.deepEqual(comparison.snapshot().branches.counterexample.state.recipients, ['Email', 'SMS']);
  assert.deepEqual(comparison.snapshot().branches.reference.state.recipients, ['Email', 'SMS']);
  comparison.reset();
  assert.equal(await comparison.applyAction({email: false, sms: false, push: false}), true);
  assert.deepEqual(comparison.snapshot().branches.counterexample.state.recipients, ['Email', 'SMS']);
  assert.deepEqual(comparison.snapshot().branches.reference.state.recipients, []);
});

test('one action shares frozen input across isolated branches and reset invalidates its wait', async () => {
  const [channels] = await loadExperiments();
  const createComparison = await loadComparisonFactory();
  const calls = [];
  let releaseWait;
  let waitSignal;
  const experiment = withObservedRuns(channels, calls);
  const comparison = createComparison(experiment, {
    wait: signal => {
      waitSignal = signal;
      return new Promise(resolve => { releaseWait = resolve; });
    }
  });
  const input = {email: true, sms: false, push: true};
  const accepted = comparison.applyAction(input);
  assert.ok(accepted instanceof Promise);
  assert.equal(comparison.snapshot().busy, true);
  const duplicate = comparison.applyAction({email: false, sms: true, push: false});
  assert.ok(duplicate instanceof Promise);
  assert.equal(await duplicate, false, 'an action during playback must be rejected');
  input.push = false;
  await Promise.resolve();

  assert.equal(calls.length, 2, 'each branch must run once for the accepted action');
  assert.equal(calls[0].input, calls[1].input, 'both branches must share one input snapshot');
  assert.equal(Object.isFrozen(calls[0].input), true, 'the shared input snapshot must be immutable');
  assert.deepEqual(calls[0].input, {email: true, sms: false, push: true});
  assert.notEqual(calls[0].state, calls[1].state, 'branch states must be independent clones');
  assert.notEqual(calls[0].state, channels.initial.state);
  assert.deepEqual(calls[0].state, channels.initial.state);
  assert.deepEqual(calls[1].state, channels.initial.state);
  assert.ok(waitSignal instanceof AbortSignal, 'wait must receive an abort signal');

  comparison.reset();
  assert.equal(comparison.snapshot().busy, false);
  assert.deepEqual(comparison.snapshot().branches.counterexample.state, channels.initial.state);
  assert.deepEqual(comparison.snapshot().branches.reference.state, channels.initial.state);
  assert.equal(waitSignal.aborted, true, 'reset must invalidate the active wait');
  releaseWait?.();
  assert.equal(await accepted, false, 'an invalidated action must not report success');
  assert.deepEqual(comparison.snapshot().branches.counterexample.state, channels.initial.state);
  assert.deepEqual(comparison.snapshot().branches.reference.state, channels.initial.state);
});

test('settlement comparison isolates the optional observer failure', async () => {
  const [, settlement] = await loadExperiments();
  const createComparison = await loadComparisonFactory();
  const comparison = createComparison(settlement, {wait: async () => {}});

  assert.equal(await comparison.applyAction({failOptional: true}), true);
  const {counterexample, reference} = comparison.snapshot().branches;
  assert.equal(counterexample.state.availableCents, 10000);
  assert.equal(reference.state.availableCents, 2000);
  assert.ok(Array.isArray(reference.state.failures));
  assert.equal(reference.state.failures.length, 1);
  assert.equal(typeof reference.state.failures[0], 'string');
  assert.match(reference.state.failures[0], /optional/i);
});
