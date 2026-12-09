import assert from 'node:assert/strict';
import {existsSync} from 'node:fs';
import {test} from 'node:test';
import {resolve} from 'node:path';
import {pathToFileURL} from 'node:url';

const lessonPath = 'lessons/module-11.js';
const simulationPath = 'simulation.js';
const cases = [
  {
    "slug": "backends-for-frontends",
    "action": "Read the same pending payment in payer and operations views.",
    "counterexample": "Recomputing settlement in one backend makes the two views disagree.",
    "reference": "Both views retain the same payment status with audience-specific fields."
  },
  {
    "slug": "bloc",
    "action": "Submit twice while the same screen intent is in flight, then complete and resubmit.",
    "counterexample": "An unchecked handler generates a different identity on each click.",
    "reference": "The in-flight taps reuse the same identity. A later intent receives a new one."
  },
  {
    "slug": "client-session",
    "action": "Restore a saved 8,000-cent draft after available funds fall to 2,000 cents.",
    "counterexample": "Trusting browser-supplied values accepts the draft without checking current funds.",
    "reference": "The server revalidates the draft and rejects it at the lower balance."
  },
  {
    "slug": "composite-view",
    "action": "Render a settled payment while its timeline section is unavailable.",
    "counterexample": "Throwing from a secondary section hides the whole receipt.",
    "reference": "The settlement remains visible and the unavailable section is marked."
  },
  {
    "slug": "flux",
    "action": "Replay saved dashboard actions that include a late response.",
    "counterexample": "A direct private mutation makes one view disagree with the store.",
    "reference": "Replay reaches the same settled state as the live store."
  },
  {
    "slug": "front-controller",
    "action": "Request the known payment route and an unknown route.",
    "counterexample": "Catch-all dispatch returns success for the unknown path.",
    "reference": "The known route performs one query and the unknown route returns a not-found result."
  },
  {
    "slug": "intercepting-filter",
    "action": "Throw a request error after applying correlation and masking.",
    "counterexample": "Logging before masking records the synthetic key.",
    "reference": "The error log keeps correlation and masks the key."
  },
  {
    "slug": "microservices-aggregrator",
    "action": "Fetch a settled payment while the notification component is unavailable.",
    "counterexample": "Treating missing notification as rejection changes the payment status.",
    "reference": "The bundle retains settled payment and explicitly marks the notice unavailable."
  },
  {
    "slug": "microservices-client-side-ui-composition",
    "action": "Load the statement while the support panel fails.",
    "counterexample": "Coupled composition prevents the statement from rendering.",
    "reference": "The statement displays payment P1 despite the support failure."
  },
  {
    "slug": "model-view-controller",
    "action": "Render one accepted receipt in two formats.",
    "counterexample": "A view inferring settlement from a positive amount displays settled.",
    "reference": "Both renderers preserve the controller's accepted status."
  },
  {
    "slug": "model-view-intent",
    "action": "Deliver the earlier pending response after the newer settlement response.",
    "counterexample": "The old response replaces the settled result with pending.",
    "reference": "The model rejects stale responses and retains the settled result."
  },
  {
    "slug": "model-view-presenter",
    "action": "Present missing receipt data and then present a settled receipt.",
    "counterexample": "A DOM-dependent rule fails without browser elements.",
    "reference": "A fake view observes no data followed by settled."
  },
  {
    "slug": "model-view-viewmodel",
    "action": "Apply settlement to the view model and attempt an invalid draft submission.",
    "counterexample": "The enabled flag alone lets an invalid draft pass.",
    "reference": "The binding disables submission, and authoritative revalidation independently rejects the draft."
  },
  {
    "slug": "naked-objects",
    "action": "List the operations available for an administrative record.",
    "counterexample": "Exposing raw object members makes a balance setter available.",
    "reference": "The operator sees the supported Refresh action."
  },
  {
    "slug": "page-controller",
    "action": "Open a valid discrepancy identifier and a blank one.",
    "counterexample": "Copied route logic accepts the blank identifier and builds an incomplete path.",
    "reference": "The controller validates the identifier and routes the valid request."
  },
  {
    "slug": "page-object",
    "action": "Rename the submit and status selectors and repeat the same user-level actions.",
    "counterexample": "A helper suppressing stale-selector errors reports success without a valid status.",
    "reference": "Implementations with the current selectors submit and read the accepted status."
  },
  {
    "slug": "partial-response",
    "action": "Request only the statement identity while a receipt document is available.",
    "counterexample": "Loading and then dropping the document produces one unnecessary read.",
    "reference": "The requested identity is returned with zero document reads."
  },
  {
    "slug": "presentation-model",
    "action": "Display a locally accepted payment before and after confirmation.",
    "counterexample": "Local acceptance is labelled as confirmed.",
    "reference": "Pending shows Awaiting confirmation and settlement shows Payment confirmed."
  },
  {
    "slug": "server-session",
    "action": "Submit the same payment from mobile and desktop sessions.",
    "counterexample": "Using the session identity for the payment permits two 8,000-cent effects.",
    "reference": "Both sessions resolve one logical payment intent and only one effect."
  },
  {
    "slug": "service-to-worker",
    "action": "Render the same receipt twice.",
    "counterexample": "Rendering triggers a debit on each read.",
    "reference": "The worker lookup is callable twice and rendering produces no financial effects."
  },
  {
    "slug": "session-facade",
    "action": "Open a support snapshot and proceed with another operation.",
    "counterexample": "Holding the support transaction open blocks the next operation.",
    "reference": "The detached bundle returns after the reads and identifies the missing notice."
  },
  {
    "slug": "templateview",
    "action": "Render a receipt for one cent and for a large amount in BRL.",
    "counterexample": "Re-parsing the localized display text as invariant integers fails.",
    "reference": "The displayed amount is formatted and the original cent value remains available for accounting."
  },
  {
    "slug": "view-helper",
    "action": "Format receipt time and the BRL amount for a known accepted payment.",
    "counterexample": "A formatting helper invents a settled status.",
    "reference": "The helper produces the expected time and amount while the original status stays accepted."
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

test('module 11 exposes one runnable experiment for each mapped pattern', async () => {
  const {lessons} = await load(lessonPath);
  const {createComparison} = await load(simulationPath);
  assert.ok(lessons && typeof lessons === 'object', 'module 10 must export lessons');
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
