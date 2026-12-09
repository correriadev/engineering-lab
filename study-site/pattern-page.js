import {readCatalogue, resolveLesson} from './catalogue.js?v=2';
import {createComparison} from './simulation.js?v=9';
import {makeScene} from './scene-view.js?v=9';

const app = document.querySelector('#lesson-app');

function element(tag, className, text) {
  const node = document.createElement(tag);
  if (className) node.className = className;
  if (text !== undefined) node.textContent = text;
  return node;
}

function catalogueLink(label = 'Back to all patterns') {
  const link = element('a', 'button-link', label);
  link.href = './index.html' + new URL(import.meta.url).search;
  return link;
}

function showRecovery(title, detail) {
  app.replaceChildren();
  const recovery = element('section', 'notice notice-error recovery-card');
  recovery.setAttribute('role', 'alert');
  recovery.append(element('p', 'eyebrow', 'Pattern field guide'), element('h1', '', title), element('p', 'recovery-copy', detail), catalogueLink());
  app.append(recovery);
}

function patternIcon(entry) {
  const observer = entry.slug === 'observer';
  const icon = element('span', observer ? 'observer-mark lesson-icon' : 'pattern-icon lesson-icon');
  icon.setAttribute('aria-hidden', 'true');
  if (observer) {
    icon.append(element('i'));
  } else {
    for (const bit of entry.icon) {
      icon.append(element('i', bit === '1' ? 'is-filled' : ''));
    }
  }
  return icon;
}

function validLesson(lesson) {
  return Boolean(lesson && Array.isArray(lesson.experiments) && lesson.experiments.length && lesson.experiments.every(experiment =>
    experiment && typeof experiment.id === 'string' && typeof experiment.title === 'string'
      && Array.isArray(experiment.controls) && experiment.initial && typeof experiment.initial.result === 'string'
      && experiment.initial.state && Object.keys(experiment.branches ?? {}).sort().join(',') === 'counterexample,reference'
      && ['counterexample', 'reference'].every(name => {
        const branch = experiment.branches[name];
        if (!Array.isArray(branch.nodes) || !Array.isArray(branch.edges) || typeof branch.run !== 'function') return false;
        const ids = new Set(branch.nodes.map(node => node.id));
        return branch.nodes.length > 0 && ids.size === branch.nodes.length
          && branch.nodes.every(node => typeof node.id === 'string' && typeof node.label === 'string')
          && branch.edges.every(edge => ids.has(edge.from) && ids.has(edge.to) && typeof edge.label === 'string');
      })
  ));
}

function detailHeader(entry, hasChannelChallenge) {
  const header = element('section', 'lesson-intro');
  const intro = element('div', 'lesson-intro-copy');
  const eyebrow = element('p', 'eyebrow', entry.family
    ? `${entry.family} pattern · ${entry.capability}`
    : entry.capability);
  const title = element('h1', 'lesson-title', entry.name);
  title.id = 'lesson-title';
  header.setAttribute('aria-labelledby', title.id);
  const titleRow = element('div', 'lesson-title-row');
  titleRow.append(title);
  if (entry.icon) titleRow.append(patternIcon(entry));
  intro.append(eyebrow, titleRow, element('p', 'lede', entry.scenario));

  const card = element('aside', 'challenge-note');
  const mark = element('span', 'challenge-mark', hasChannelChallenge ? '◎' : '!');
  mark.setAttribute('aria-hidden', 'true');
  const copy = element('div');
  const label = element('p', 'eyebrow', hasChannelChallenge ? 'Challenge' : 'Counterexample');
  copy.append(label, element('strong', '', hasChannelChallenge ? 'Switch SMS for Push.' : entry.counterexample));
  const hint = element('p', 'challenge-hint', 'Publish an update for Email and Push.');
  if (hasChannelChallenge) copy.append(hint);
  card.append(mark, copy);
  header.append(intro, card);
  return {header, challenge: hasChannelChallenge ? {card, mark, label, hint} : null};
}

function branchHeading(experiment, name) {
  if (experiment.id === 'notification-channels') return name === 'counterexample' ? 'Fixed calls' : 'Observer subscriptions';
  if (experiment.id === 'settlement-failure') return name === 'counterexample' ? 'Direct callback chain' : 'Isolated observer';
  return name === 'counterexample' ? 'Counterexample' : 'Reference implementation';
}

function currentInput(checks) {
  return Object.fromEntries(checks.map(({control, input}) => [control.id, input.checked]));
}

function makeExperiment(experiment, entry, challenge) {
  const isChannelExperiment = experiment.id === 'notification-channels';
  const section = element('section', 'experiment-card');
  section.id = `experiment-${experiment.id}`;
  section.setAttribute('aria-label', experiment.title);

  const controlPanel = element('div', 'control-panel');
  const intro = element('div', 'control-copy');
  const title = isChannelExperiment ? 'Requested channels' : experiment.title;
  const showControlTitle = title.toLowerCase() !== entry.name.toLowerCase();
  if (showControlTitle) intro.append(element('h2', 'control-title', title));
  intro.append(element('p', 'experiment-action', isChannelExperiment
    ? 'Same request in both scenes'
    : experiment.action));
  controlPanel.append(intro);

  const fieldset = element('fieldset', 'control-fieldset');
  fieldset.append(element('legend', 'sr-only', isChannelExperiment ? 'Requested channels' : 'Experiment settings'));
  const checkList = element('div', 'control-list');
  const checks = [];
  for (const control of experiment.controls) {
    const wrapper = element('label', 'native-check');
    const input = document.createElement('input');
    input.type = 'checkbox';
    input.checked = Boolean(control.initial);
    input.id = `${experiment.id}-${control.id}`;
    input.name = input.id;
    const text = element('span', '', control.label);
    wrapper.append(text, input);
    checkList.append(wrapper);
    checks.push({control, input});
  }
  fieldset.append(checkList);
  const actions = element('div', 'experiment-actions');
  const runLabel = isChannelExperiment ? 'Publish event'
    : experiment.id === 'sidecar-restart' ? 'Restart collector' : 'Run both branches';
  const run = element('button', 'primary-button', runLabel);
  run.type = 'button';
  const reset = element('button', 'secondary-button', 'Reset experiment');
  reset.type = 'button';
  actions.append(reset, run);
  if (checks.length) controlPanel.append(fieldset);
  controlPanel.append(actions);
  section.append(controlPanel);

  const pair = element('div', 'branch-pair');
  const views = {};
  const comparison = createComparison(experiment, {onChange: snapshot => renderPair(snapshot)});

  for (const name of ['counterexample', 'reference']) {
    const panel = element('article', `branch-panel branch-${name}`);
    const panelHeader = element('header', 'branch-heading');
    const heading = branchHeading(experiment, name);
    panelHeader.append(element(showControlTitle ? 'h3' : 'h2', '', heading));
    if (isChannelExperiment) {
      panelHeader.append(element('p', '', name === 'counterexample'
        ? 'The publisher calls the channels wired into its code.'
        : 'Each channel can subscribe to the same event.'));
    }
    const figure = element('figure', 'diagram-figure');
    const scene = makeScene(experiment.branches[name], heading);
    figure.append(scene.stage);
    const result = element('div', 'branch-result');
    result.setAttribute('role', 'status');
    const resultLabel = element('p', 'result-label');
    const outcome = element('p', 'branch-outcome');
    result.append(resultLabel, outcome);
    panel.append(panelHeader, figure, result);
    pair.append(panel);
    views[name] = {scene, result, resultLabel, outcome};
  }
  section.append(pair);

  function renderPair(snapshot = comparison.snapshot()) {
    if (isChannelExperiment && challenge) {
      const recipients = snapshot.branches.reference.state.recipients;
      const complete = !snapshot.busy && recipients.length === 2
        && recipients.includes('Email') && recipients.includes('Push');
      challenge.card.dataset.complete = String(complete);
      challenge.mark.textContent = complete ? '✓' : '◎';
      challenge.label.textContent = complete ? 'Challenge complete' : 'Challenge';
      challenge.hint.textContent = complete
        ? 'The Observer branch reached Email and Push.'
        : 'Publish an update for Email and Push.';
    }
    for (const {input: checkbox} of checks) checkbox.disabled = snapshot.busy;
    run.setAttribute('aria-disabled', String(snapshot.busy));

    for (const [name, view] of Object.entries(views)) {
      const branchState = snapshot.branches[name];
      view.scene.update(branchState, snapshot.busy);
      const finished = branchState.frameCount > 0 && !snapshot.busy;
      view.result.dataset.complete = String(finished);
      const label = finished ? 'Outcome' : snapshot.busy
        ? `Step ${branchState.frameIndex} of ${branchState.frameCount}`
        : 'Starting state';
      if (view.resultLabel.textContent !== label) view.resultLabel.textContent = label;
      if (view.outcome.textContent !== branchState.result) view.outcome.textContent = branchState.result;
    }
  }

  for (const {input: checkbox} of checks) checkbox.addEventListener('change', () => comparison.reset());
  run.addEventListener('click', async () => {
    try {
      await comparison.applyAction(currentInput(checks));
    } catch (error) {
      const message = element('p', 'notice notice-error', 'This trace could not be completed. Reset the experiment and try again.');
      section.append(message);
      console.error('Pattern experiment failed.', error);
    }
  });
  reset.addEventListener('click', () => {
    for (const {control, input} of checks) input.checked = Boolean(control.initial);
    comparison.reset();
  });
  renderPair();
  return section;
}

async function openLesson() {
  if (app.dataset.lesson === 'sidecar') {
    const {entry, lesson} = await import('./lessons/sidecar.js?v=9');
    renderLesson(entry, lesson, 'patterns/004-sidecar', 'python3 -m unittest -v');
    return;
  }

  let entries;
  try {
    entries = await readCatalogue();
  } catch (error) {
    showRecovery('The pattern list is unavailable.', 'The catalogue data is unavailable or malformed. Return to the catalogue and reload it to try again.');
    console.error('Unable to read the pattern catalogue.', error);
    return;
  }

  const entry = resolveLesson(entries, new URLSearchParams(window.location.search));
  if (!entry) {
    showRecovery('This pattern link is incomplete or invalid.', 'Choose one pattern from the catalogue. Links with a missing, repeated, or unknown pattern name cannot be opened.');
    return;
  }

  const moduleId = String(entry.module).padStart(2, '0');
  let lesson;
  try {
    const moduleAsset = await import(`./lessons/module-${moduleId}.js?v=10`);
    lesson = moduleAsset.lessons?.[entry.slug];
  } catch (error) {
    showRecovery('This lesson module is unavailable.', 'Its lesson or animation could not be loaded. Return to the catalogue to choose another pattern.');
    console.error(`Unable to load module ${entry.module}.`, error);
    return;
  }

  if (!validLesson(lesson)) {
    showRecovery('A detailed experiment is not available for this pattern yet.', 'The lesson asset is missing this pattern entry or has an invalid shape. Browse the catalogue to continue.');
    return;
  }

  renderLesson(entry, lesson, entry.testFile.split('/').slice(0, -1).join('/'), 'dotnet test');
}

function renderLesson(entry, lesson, folder, command) {
  const hasChannelChallenge = lesson.experiments.some(experiment => experiment.id === 'notification-channels');
  const {header, challenge} = detailHeader(entry, hasChannelChallenge);
  const experimentList = element('div', 'experiment-list');
  for (const experiment of lesson.experiments) {
    experimentList.append(makeExperiment(experiment, entry, challenge));
  }
  const scope = element('details', 'lesson-evidence');
  scope.append(element('summary', '', 'Lesson scope'), element('p', '', entry.limits));
  const project = element('p', 'notice');
  project.append('Run the standalone example from ', element('code', '', folder), ' with ', element('code', '', command), '.');
  app.replaceChildren(header, experimentList, project, scope);
  document.title = `${entry.name} · Pattern field guide`;
}

openLesson().catch(error => {
  showRecovery('The experiment could not be opened.', 'Reload this page or return to the catalogue to try another pattern.');
  console.error('Unable to render lesson.', error);
});
