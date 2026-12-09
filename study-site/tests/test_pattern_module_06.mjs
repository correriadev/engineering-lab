import assert from 'node:assert/strict';
import {existsSync} from 'node:fs';
import {test} from 'node:test';
import {resolve} from 'node:path';
import {pathToFileURL} from 'node:url';

const lessonPath = 'lessons/module-06.js';
const simulationPath = 'simulation.js';
const cases = [
  ["active-object", "Block the first account command and queue a release behind it.", "Bypassing the mailbox applies an effect before the queued reservation.", "The mailbox runs reservation before the queued release."],
  ["actor-model", "Reserve 8,000 cents, recreate the actor and retry.", "A fresh volatile actor forgets the reservation and can accept it again.", "Replaying the journal restores the actor to 2,000 cents available."],
  ["async-method-invocation", "Start a lookup that fails after the caller returns.", "Discarding the task reports completion and hides the later failure.", "Awaiting the task observes the lookup error."],
  ["balking", "Start one batch twice and then start a distinct batch on the same day.", "A day-level flag discards the distinct batch.", "The repeat is rejected, the distinct batch runs, and the original can be restarted after completion."],
  ["callback", "Start lookup A then B and deliver A's response last.", "Binding to the last lookup assigns settled to B.", "The callback settles A and leaves B untouched."],
  ["double-checked-locking", "Race readers while building the external code table.", "Publishing a mutable table too early lets a reader observe missing data.", "Exactly one initialization publishes the completed table."],
  ["fork-join", "Split the three-line statement into two partitions and total it.", "Overlapping slices double-count the negative boundary and report 8,000 cents.", "Disjoint partitions join to 9,000 cents."],
  ["guarded-suspension", "Wait on an empty channel, try another account operation and cancel the wait.", "Holding the account lock during the wait prevents another operation from acquiring it.", "Waiting leaves the lock available and responds to cancellation."],
  ["half-sync-half-async", "Queue a second message while the only transactional worker is occupied.", "Opening transactions on receipt consumes a second transaction before a slot is available.", "The second transaction opens only after the first completes."],
  ["leader-followers", "Hold a worker's task while another item arrives.", "Retaining leadership throughout the work prevents a second receiver from acquiring leadership.", "The follower accepts another task before the first completes."],
  ["lockable-object", "Race reservations for one account, then use an independent replica.", "Assuming process-local locks coordinate replicas permits another reservation on the replica.", "The single account object's lock permits one reservation inside its own boundary."],
  ["master-worker", "Lose a worker after assigning partition 7 and request reassignment.", "Acknowledging at dispatch makes the lost partition unavailable for retry.", "Partition 7 returns to the queue, is reassigned and stays complete after acknowledgment."],
  ["monitor", "Give two readers one readiness signal for a single row.", "Treating the signal as data lets the second reader dequeue from an empty queue.", "Readers recheck availability and only one gets row 7."],
  ["object-pool", "Return a used export buffer and rent it to the next client.", "The next client sees the previous value 42.", "The same buffer can be reused with cleared contents."],
  ["producer-consumer", "Write two rows into a one-slot channel while the consumer is paused.", "The unbounded queue accepts both rows during the pause.", "The second write waits for or reports full until the first row is consumed."],
  ["promise", "Complete a lookup with a result, a timeout or cancellation.", "A timeout handler reports settled as a successful result.", "Result, timeout and cancellation remain distinct outcomes."],
  ["reactor", "Block one handler on I/O and present a second ready callback.", "A serial dispatch loop prevents the second callback from running.", "The second callback runs while the first operation is waiting."],
  ["thread-pool-executor", "Submit eight export jobs while workers are blocked.", "Unbounded submission starts eight jobs in the fixture.", "The bounded executor starts two jobs and drains the remainder after release."],
  ["thread-specific-storage", "Resume the same lookup on a different thread.", "The new thread's local storage has no payment identity.", "The logical operation context still carries P1."]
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

test('module 06 exposes one runnable experiment for each mapped pattern', async () => {
  const {lessons} = await load(lessonPath);
  const {createComparison} = await load(simulationPath);
  assert.ok(lessons && typeof lessons === 'object', 'module 06 must export lessons');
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
