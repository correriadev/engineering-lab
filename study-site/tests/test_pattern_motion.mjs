import assert from 'node:assert/strict';
import {readFileSync} from 'node:fs';
import {test} from 'node:test';

const entries = JSON.parse(readFileSync(new URL('../data/catalogue.json', import.meta.url)));
const modules = await Promise.all(Array.from({length: 11}, (_, index) =>
  import(`../lessons/module-${String(index + 1).padStart(2, '0')}.js`)));

function* inputsFor(controls) {
  for (let flags = 0; flags < 2 ** controls.length; flags += 1) {
    yield Object.fromEntries(controls.map(({id}, index) => [id, Boolean(flags & (1 << index))]));
  }
}

test('every comparison models its visible movements with named participants and actions', () => {
  let lessons = 0;
  for (const entry of entries) {
    const lesson = modules[entry.module - 1].lessons[entry.slug];
    lessons += 1;
    for (const experiment of lesson.experiments) {
      for (const [name, branch] of Object.entries(experiment.branches)) {
        const context = `${entry.slug} / ${experiment.id} / ${name}`;
        const usedEdges = new Set();
        const nodeIds = new Set(branch.nodes.map(node => node.id));
        const edges = new Map(branch.edges.map(edge => [edge.id, edge]));
        for (const input of inputsFor(experiment.controls)) {
          const {frames} = branch.run(structuredClone(experiment.initial.state), input);
          assert.ok(frames.every(frame => frame.activeNodes.length > 0), context);
          assert.ok(frames[0].activeEdges.length > 0, `${context} first frame must show its triggering movement`);
          for (const frame of frames) {
            for (const id of frame.activeEdges) {
              const edge = edges.get(id);
              assert.ok(edge && nodeIds.has(edge.from) && nodeIds.has(edge.to), `${context} / ${id}`);
              assert.doesNotMatch(edge.label, /^Step \d+$/, `${context} needs a named action`);
              usedEdges.add(id);
            }
          }
        }
        assert.equal(usedEdges.size, edges.size, `${context} has a route that never runs`);
      }
    }
  }
  assert.equal(lessons, 192);
});

test('Builder animates a shared list mutating the first receipt and a copied snapshot staying independent', () => {
  const [experiment] = modules[0].lessons.builder.experiments;
  function secondStep(name) {
    const branch = experiment.branches[name];
    const {frames} = branch.run(experiment.initial.state, {});
    return branch.edges.filter(edge => frames[1].activeEdges.includes(edge.id));
  }
  const failure = secondStep('counterexample');
  assert.ok(failure.some(route => route.label === 'Receipt 1 now sees both'));
  const reference = secondStep('reference');
  assert.ok(reference.some(route => route.label === 'Copy first and second'));
  assert.ok(reference.some(route => route.label === 'Still has only first'));
});

test('Sidecar shows workload writes continuing during the collector restart', async () => {
  const {lesson} = await import('../lessons/sidecar.js');
  const [experiment] = lesson.experiments;
  const counterexample = experiment.branches.counterexample.run(experiment.initial.state, {});
  const reference = experiment.branches.reference.run(experiment.initial.state, {});
  assert.equal(counterexample.state.sameWorkloadProcess, false);
  assert.equal(reference.state.sameWorkloadProcess, true);
  assert.ok(reference.state.sequenceDuringRestart > counterexample.state.sequenceDuringRestart);

  const paused = reference.frames[1];
  const routes = experiment.branches.reference.edges.filter(edge => paused.activeEdges.includes(edge.id));
  assert.ok(routes.some(edge => edge.blocked && edge.label === 'No collector reads during the pause'));
  assert.ok(routes.some(edge => !edge.blocked && edge.label.includes('Continue writing')));
});

test('Observer dispatch uses selected paths and reaches the projection after a listener throws', () => {
  const [channels, settlement] = modules[4].lessons.observer.experiments;
  const delivery = channels.branches.reference.run(channels.initial.state, {email: true, sms: false, push: true});
  assert.deepEqual(delivery.frames[0].activeEdges, ['publish']);
  assert.deepEqual(delivery.frames[1].activeEdges, ['subscription-email', 'subscription-push']);

  const failed = settlement.branches.counterexample.run(settlement.initial.state, {failOptional: true});
  assert.deepEqual(failed.frames.at(-1).activeEdges, ['blocked-projection']);
  assert.ok(!failed.frames.at(-1).activeNodes.includes('projection'));
  const isolated = settlement.branches.reference.run(settlement.initial.state, {failOptional: true});
  assert.ok(isolated.frames[1].activeEdges.includes('report-failure'));
  assert.deepEqual(isolated.frames.at(-1).activeEdges, ['notify-projection']);
});
