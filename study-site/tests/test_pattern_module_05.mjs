import assert from 'node:assert/strict';
import {existsSync} from 'node:fs';
import {test} from 'node:test';
import {resolve} from 'node:path';
import {pathToFileURL} from 'node:url';

const lessonPath = 'lessons/module-05.js';
const simulationPath = 'simulation.js';
const cases = [
  ["command", "Execute and redeliver the same immutable initiation command.", "Requeuing with another intent identifier applies a second 8,000-cent effect.", "The original identifier applies one effect and the replay is ignored."],
  ["command-query-responsibility-segregation", "Pause the statement projector and request a 5,000-cent reservation after the authoritative debit.", "The lagging statement still shows enough money and would allow the request.", "The write model rejects the request. The projection catches up independently."],
  ["commander", "Lose the submission response and resume completion from a checkpoint.", "Restarting from the beginning sends the instruction a second time.", "The recorded send is reused and reconciliation reaches settled with one send."],
  ["data-bus", "Send one settlement fact to ledger and export readers and attempt a reader-side mutation.", "A mutable shared record allows a reader to change the amount to zero.", "Both readers receive the same 8,000-cent fact."],
  ["event-aggregator", "Open and close the dashboard repeatedly and publish one update.", "Leaked subscriptions invoke the update handler three times.", "A closed dashboard unsubscribes and the active dashboard handles the update once."],
  ["event-based-asynchronous", "Cancel one wait and publish a later settlement to the remaining reader.", "Interpreting the cancelled wait as payment cancellation releases the hold and prevents later confirmation.", "Only the wait ends. The hold stays in place and the other reader receives the settlement."],
  ["event-driven-architecture", "Confirm settlement while the optional notification handler fails.", "The required synchronous notification prevents the statement update.", "The statement reaches 2,000 cents despite the notification error."],
  ["event-queue", "Fill a one-slot queue, restart it and recover from the history.", "Treating the volatile queue as durable loses the queued event on restart.", "The bounded queue signals full and durable history supplies the replay."],
  ["event-sourcing", "Replay the recorded history into an empty settlement projection.", "Replaying through the transfer sender makes a second external call for P1.", "Projection replay reconstructs 1,000 cents available without issuing a transfer."],
  ["mediator", "Reserve 8,000 cents through the mediator and then attempt another 3,000.", "A mediator that owns a separate balance can disagree with the wallet.", "The mediator routes to the balance owner and the second reservation is rejected."],
  ["memento", "Restore an edited draft and attempt to apply the same undo idea to a settled payment.", "A local balance undo shows 10,000 cents while the external statement still shows 2,000.", "The draft returns to recipient B and the settled financial state remains authoritative."],
  ["microservices-idempotent-consumer", "Interrupt the consumer around the inbox-and-debit commit and redeliver.", "An inbox marker committed without its effect causes a retry to skip a debit.", "The atomic inbox and debit keep one 8,000-cent effect across redelivery."],
  ["microservices-messaging", "Decode the same event in two supported envelope versions and change its arrival time.", "Arrival-time identity treats the two deliveries as different events.", "Both envelope versions resolve to the same event identity."],
  ["poison-pill", "Enqueue two exports, close the worker and try to enqueue a third.", "A sentinel inserted ahead of trailing admitted work leaves an item unprocessed.", "Closure rejects the third item and both admitted items finish."],
  ["polling-publisher", "Interrupt polling before the checkpoint, reopen the store and replay.", "A cursor advanced in advance skips an unapplied payment after restart.", "The durable cursor and effect move together and replay reaches 8,400 cents once."],
  ["publish-subscribe", "Publish one settlement to a receipt reader and an audit reader.", "The first reader drains a shared queue and the second cannot receive the event.", "Both independent queues deliver the same settlement once."],
  ["saga", "Lose the response after the participant settles and reconcile the same instruction.", "Releasing on timeout makes 10,000 cents available and prevents applying later confirmation.", "The reservation survives uncertainty. Confirmation yields 2,000 cents available and one 8,000-cent debit."],
  ["state", "Apply a late pending update after a settled update.", "Using arrival order moves the display back to pending.", "The terminal settled state is retained."],
  ["transactional-outbox", "Commit a payment, then reopen the outbox with a new connection before publication.", "Separate writes leave an accepted payment without a recoverable event.", "The durable outbox retains the payment event for the resumed relay."]
];
const expectedSlugs = [...cases.map(([slug]) => slug), 'observer'];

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

test('module 05 exports exactly 20 lessons and runs each mapped pattern', async () => {
  const {lessons} = await load(lessonPath);
  const {createComparison} = await load(simulationPath);
  assert.ok(lessons && typeof lessons === 'object', 'module 05 must export lessons');
  assert.equal(typeof createComparison, 'function');

  const actualSlugs = Object.keys(lessons).sort();
  const sortedExpectedSlugs = [...expectedSlugs].sort();
  const missing = sortedExpectedSlugs.filter(slug => !Object.hasOwn(lessons, slug));
  const unexpected = actualSlugs.filter(slug => !sortedExpectedSlugs.includes(slug));
  assert.deepEqual(actualSlugs, sortedExpectedSlugs,
    `module 05 must export exactly 20 lesson slugs; missing: ${missing.join(', ') || 'none'}; unexpected: ${unexpected.join(', ') || 'none'}`);

  assert.ok(Array.isArray(lessons.observer.experiments), 'Observer pilot experiments must remain available');
  assert.deepEqual(
    lessons.observer.experiments.map(({id}) => id).sort(),
    ['notification-channels', 'settlement-failure'],
    'Observer pilot must retain both experiment IDs'
  );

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
