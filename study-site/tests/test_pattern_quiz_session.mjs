import assert from 'node:assert/strict';
import {existsSync} from 'node:fs';
import {test} from 'node:test';
import {resolve} from 'node:path';
import {pathToFileURL} from 'node:url';

const sessionPath = 'quiz-session.js';
const roundPath = 'quiz-round.js';
const questionPath = 'quiz-questions.js';

async function loadQuizModules() {
  const sessionFilename = resolve(sessionPath);
  assert.ok(
    existsSync(sessionFilename),
    `missing production behavior: ${sessionPath} must persist and restore validated quiz rounds`
  );

  const [session, round, bank] = await Promise.all([
    import(pathToFileURL(sessionFilename)),
    import(pathToFileURL(resolve(roundPath))),
    import(pathToFileURL(resolve(questionPath)))
  ]);

  for (const name of ['loadRound', 'saveRound']) {
    assert.equal(typeof session[name], 'function', `quiz session must export ${name}`);
  }
  for (const name of ['createRound', 'checkAnswer', 'advanceRound']) {
    assert.equal(typeof round[name], 'function', `quiz round must export ${name}`);
  }
  assert.ok(Array.isArray(bank.questions), 'question bank must export a questions array');
  assert.equal(typeof bank.roundSize, 'number', 'question bank must export its round size');
  assert.equal(typeof bank.bankRevision, 'number', 'question bank must export its revision');

  return {session, round, bank};
}

function memoryStorage(initial = {}) {
  const values = new Map(Object.entries(initial));
  const accessedKeys = [];
  return {
    values,
    accessedKeys,
    getStorage: () => ({
      getItem(key) {
        accessedKeys.push(key);
        return values.has(key) ? values.get(key) : null;
      },
      setItem(key, value) {
        accessedKeys.push(key);
        values.set(key, String(value));
      },
      removeItem(key) {
        accessedKeys.push(key);
        values.delete(key);
      }
    })
  };
}

function stateAfterAnswers(api, bank, count, {holdLast = false, random = () => 0.37} = {}) {
  let state = api.createRound(bank.questions, bank.roundSize, random);
  for (let index = 0; index < count; index++) {
    const question = bank.questions.find(item => item.id === state.questionIds[state.index]);
    assert.ok(question, `round references a bank question at position ${state.index}`);
    state = api.checkAnswer(state, question, question.bestChoiceId);
    if (holdLast && index === count - 1) break;
    state = api.advanceRound(state);
  }
  return state;
}

function assertDrawIsValid(round, bank) {
  assert.equal(round.questionIds.length, 5, 'a saved round must contain five question IDs');
  assert.equal(new Set(round.questionIds).size, 5, 'a saved round must contain distinct question IDs');
  const knownIds = new Set(bank.questions.map(question => question.id));
  for (const id of round.questionIds) {
    assert.ok(knownIds.has(id), `a saved round must use a known question ID: ${id}`);
  }
  for (const [index, choiceId] of round.answers.entries()) {
    const question = bank.questions.find(item => item.id === round.questionIds[index]);
    assert.ok(question.choices.some(choice => choice.id === choiceId), `answer ${index} must be a submitted choice for its question`);
  }
}

function savedEnvelope(bank, round, overrides = {}) {
  return JSON.stringify({formatVersion: 1, bankRevision: bank.bankRevision, round, ...overrides});
}

test('session restores committed choices in answering, feedback, and completed rounds', async () => {
  const {session, round, bank} = await loadQuizModules();
  const portalIntentBytes = ' { "signature" : "payment-request", "key" : "pending-key" } ';
  const cases = [
    ['answering', stateAfterAnswers(round, bank, 2)],
    ['feedback', stateAfterAnswers(round, bank, 3, {holdLast: true})],
    ['summary', stateAfterAnswers(round, bank, 5)]
  ];

  assert.equal(session.quizSessionKey, 'instant-payment-pattern-quiz:v1');
  for (const [phase, state] of cases) {
    assert.equal(state.phase, phase, `test data must be a real ${phase} round`);
    assertDrawIsValid(state, bank);

    const storage = memoryStorage({'pix-open-intent': portalIntentBytes});
    assert.equal(session.saveRound(state, bank.bankRevision, storage.getStorage), true);
    assert.deepEqual(JSON.parse(storage.values.get(session.quizSessionKey)), {
      formatVersion: 1,
      bankRevision: bank.bankRevision,
      round: state
    });

    assert.deepEqual(session.loadRound(bank, storage.getStorage), state, `${phase} state and committed choices must restore exactly`);
    assert.deepEqual(storage.accessedKeys, [session.quizSessionKey, session.quizSessionKey]);
    assert.equal(storage.values.get('pix-open-intent'), portalIntentBytes, 'quiz persistence must preserve the portal intent bytes');
  }
});

test('an in-progress round from the previous release is restored and saved under the instant payment key', async () => {
  const {session, round, bank} = await loadQuizModules();
  const previousKey = 'pix-pattern-quiz:v1';
  const answering = stateAfterAnswers(round, bank, 2);
  const feedback = stateAfterAnswers(round, bank, 3, {holdLast: true});
  const previousEnvelope = savedEnvelope(bank, answering);
  const storage = memoryStorage({[previousKey]: previousEnvelope});

  assert.deepEqual(session.loadRound(bank, storage.getStorage), answering);
  assert.equal(session.saveRound(feedback, bank.bankRevision, storage.getStorage), true);
  assert.equal(storage.values.get(session.quizSessionKey), savedEnvelope(bank, feedback));
  assert.equal(storage.values.get(previousKey), previousEnvelope);
  assert.deepEqual(session.loadRound(bank, storage.getStorage), feedback);
});

test('missing or invalid saved data returns null and starts a clean round', async () => {
  const {session, round, bank} = await loadQuizModules();
  const answering = stateAfterAnswers(round, bank, 2);
  const feedback = stateAfterAnswers(round, bank, 3, {holdLast: true});
  const completed = stateAfterAnswers(round, bank, 5);
  const duplicateQuestion = structuredClone(answering);
  duplicateQuestion.questionIds[4] = duplicateQuestion.questionIds[0];
  const unknownQuestion = structuredClone(answering);
  unknownQuestion.questionIds[4] = 'unknown-question';
  const unknownAnswer = structuredClone(answering);
  unknownAnswer.answers[1] = 'unknown-choice';
  const answerGap = structuredClone(answering);
  answerGap.answers[1] = null;
  const answeringPositionMismatch = {...structuredClone(answering), index: 3};
  const feedbackWithoutCurrentChoice = {...structuredClone(feedback), answers: feedback.answers.slice(0, -1)};
  const prematureSummary = {...structuredClone(completed), index: 3};
  const cases = [
    ['malformed JSON', '{'],
    ['stored null', 'null'],
    ['wrong format version', savedEnvelope(bank, answering, {formatVersion: 2})],
    ['different bank revision', savedEnvelope(bank, answering, {bankRevision: bank.bankRevision + 1})],
    ['duplicate question IDs', savedEnvelope(bank, duplicateQuestion)],
    ['unknown question ID', savedEnvelope(bank, unknownQuestion)],
    ['unknown submitted choice', savedEnvelope(bank, unknownAnswer)],
    ['a gap in submitted choices', savedEnvelope(bank, answerGap)],
    ['answering position inconsistent with choices', savedEnvelope(bank, answeringPositionMismatch)],
    ['feedback without its current choice', savedEnvelope(bank, feedbackWithoutCurrentChoice)],
    ['summary before the final position', savedEnvelope(bank, prematureSummary)],
    ['unsupported phase', savedEnvelope(bank, {...answering, phase: 'restoring'})]
  ];

  assert.equal(session.loadRound(bank, memoryStorage().getStorage), null, 'an empty storage slot must start a fresh quiz');
  for (const [label, stored] of cases) {
    const storage = memoryStorage({[session.quizSessionKey]: stored});
    assert.equal(session.loadRound(bank, storage.getStorage), null, `${label} must be discarded`);
  }
});

test('storage access failures do not escape the session helpers', async () => {
  const {session, round, bank} = await loadQuizModules();
  const freshRound = round.createRound(bank.questions, bank.roundSize, () => 0.2);
  const getterDenied = () => { throw new Error('storage is unavailable'); };
  let restored;
  let getterSaveResult;
  assert.doesNotThrow(() => { restored = session.loadRound(bank, getterDenied); });
  assert.equal(restored, null);
  assert.doesNotThrow(() => { getterSaveResult = session.saveRound(freshRound, bank.bankRevision, getterDenied); });
  assert.equal(getterSaveResult, false);

  const readDenied = () => ({getItem() { throw new Error('read is unavailable'); }});
  assert.doesNotThrow(() => { restored = session.loadRound(bank, readDenied); });
  assert.equal(restored, null);

  const writeDenied = () => ({setItem() { throw new Error('write is unavailable'); }});
  let writeResult;
  assert.doesNotThrow(() => { writeResult = session.saveRound(freshRound, bank.bankRevision, writeDenied); });
  assert.equal(writeResult, false);
});

test('saving a fresh round replaces the completed round for restart', async () => {
  const {session, round, bank} = await loadQuizModules();
  const completed = stateAfterAnswers(round, bank, 5, {random: () => 0});
  const restarted = round.createRound(bank.questions, bank.roundSize, () => 0.999);
  const portalIntentBytes = '{"signature":"pending-payment","key":"keep-me"}';
  const storage = memoryStorage({'pix-open-intent': portalIntentBytes});

  assert.equal(completed.phase, 'summary');
  assert.equal(restarted.phase, 'answering');
  assert.deepEqual(restarted.answers, []);
  assert.notDeepEqual(restarted.questionIds, completed.questionIds, 'restart fixture must draw a different round');
  assert.equal(session.saveRound(completed, bank.bankRevision, storage.getStorage), true);
  assert.equal(session.saveRound(restarted, bank.bankRevision, storage.getStorage), true);
  assert.deepEqual(session.loadRound(bank, storage.getStorage), restarted);
  assert.equal(storage.values.get('pix-open-intent'), portalIntentBytes);
  assert.deepEqual(storage.accessedKeys, [session.quizSessionKey, session.quizSessionKey, session.quizSessionKey]);
});
