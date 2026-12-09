import assert from 'node:assert/strict';
import {existsSync} from 'node:fs';
import {test} from 'node:test';
import {resolve} from 'node:path';
import {pathToFileURL} from 'node:url';

const lessonPath = 'lessons/module-01.js';
const simulationPath = 'simulation.js';
const cases = [
  ['abstract-document', 'Read the original receipt and an extended receipt with a channel.', 'Reading the required amount from an untyped property raises a cast error.', 'The original receipt has no channel and the extended receipt returns app. The amount stays 8,000 cents.'],
  ['abstract-factory', 'Submit the same instant payment key with matching and mismatched validator and initiator families.', 'A mismatched validator accepts the key and the initiator encodes it as an account.', 'The matching family encodes the key. The account family rejects the input.'],
  ['bridge', 'Deliver the audit format through the app and email.', 'The coupled combinations cannot deliver audit through email.', 'Both channels deliver the same audit payload through the new format.'],
  ['builder', 'Reuse one builder and add a note to the second payment.', 'The first payment gains a second note through a shared list.', 'The first payment keeps its single original note.'],
  ['component', 'Advance the simulator clock and then send one payment.', 'The coupled clock sends an additional transfer.', 'Advancing time sends nothing. The transfer records the new clock value.'],
  ['converter', 'Round-trip 8,099 cents through the amount in BRL.', 'An extra division changes the returned cent amount.', 'The conversion returns the original 8,099 cents.'],
  ['curiously-recurring-template-pattern', 'Apply the common amount step and then a key-specific builder step.', 'Casting the loosely typed result to a different specialized fixture fails.', 'The specialized builder retains the amount and its key-specific operation.'],
  ['extension-objects', 'Look up the same receipt through adapters with and without the optional capability.', 'Calling an unsupported lookup throws.', 'The unsupported adapter exposes no lookup extension. The capable adapter returns the receipt.'],
  ['factory', 'Select an unknown initiation mode and request a route.', 'The default route treats the unknown mode as an account.', 'The route factory rejects the unknown mode.'],
  ['factory-kit', 'Start a profile with the required account adapter missing and attempt a reservation.', 'The missing registration is found after the reservation leaves 2,000 cents available.', 'The profile fails validation before a reservation.'],
  ['factory-method', 'Add a receipt formatter and call both creators through their shared interface.', 'A hard-coded channel cannot select the new format.', 'The compact and existing creators return their respective formats through the same call.'],
  ['fluent-interface', 'Build a transfer with the amount missing and then supply 8,000 cents.', 'The incomplete transfer silently receives a zero amount.', 'Build reports the missing amount. With the amount supplied it produces the intended transfer.'],
  ['immutable', 'Change the amount seen by a second reader.', 'The existing reader sees the mutation through the same object.', 'The new snapshot has 300 cents and the original retains 8,000.'],
  ['money', 'Add ten one-cent values and try an amount with a third decimal place.', 'Binary floating-point addition differs from exact 0.10 BRL.', 'The total is exactly 0.10 BRL and the third decimal place is rejected.'],
  ['parameter-object', 'Swap the payer and recipient arguments for an 8,000-cent debit.', 'Interchangeable strings debit the intended recipient.', 'Named, role-specific values keep the payer identity and a reversed typed call fails compilation.'],
  ['private-class-data', 'Try to reserve above the available amount and then mutate the reservation outside the domain.', 'A public setter permits an invalid reservation and makes the balance exceed its starting amount.', 'The domain operation rejects the invalid request and preserves the available balance.'],
  ['property', 'Read the optional channel with the correct key, a misspelled name, and the wrong type.', 'An open dictionary can store the required amount under an unusable type.', 'The channel reads as app with its typed key. Invalid names and types are rejected.'],
  ['prototype', 'Clone a draft to a different recipient and edit the clone\'s notes.', 'The shallow clone shares the list and clearing it also clears the original notes.', 'The clone owns its notes and leaves the original note intact.'],
  ['role-object', 'Use the same participant as payer and receiver in successive transfers.', 'Creating another participant for the receiver introduces a second identity.', 'Both roles refer to the same participant.'],
  ['step-builder', 'Try to build a transfer before supplying a destination.', 'The unrestricted builder emits a draft with no destination.', 'The incomplete call is rejected at compile time and the full sequence produces the transfer.'],
  ['type-object', 'Apply the same amount to the registered app and kiosk channels.', 'Conflicting Boolean flags can accept the amount under an unintended policy.', 'The app accepts the amount and the kiosk rejects it through their registered types.'],
  ['value-object', 'Deduplicate two differently cased and spaced forms of the same account.', 'Reference equality retains two account objects.', 'Normalization and value equality produce one account.']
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

test('module 01 exposes one runnable experiment for each mapped pattern', async () => {
  const {lessons} = await load(lessonPath);
  const {createComparison} = await load(simulationPath);
  assert.ok(lessons && typeof lessons === 'object', 'module 01 must export lessons');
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
