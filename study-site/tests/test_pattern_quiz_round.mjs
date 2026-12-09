import assert from 'node:assert/strict';
import {existsSync} from 'node:fs';
import {test} from 'node:test';
import {resolve} from 'node:path';
import {pathToFileURL} from 'node:url';

const roundPath = 'quiz-round.js';
const questionPath = 'quiz-questions.js';

async function loadRound() {
  const filename = resolve(roundPath);
  assert.ok(existsSync(filename), `missing production behavior: ${roundPath}`);

  const roundModule = await import(pathToFileURL(filename));
  for (const name of ['createRound', 'checkAnswer', 'advanceRound', 'choiceMarkers', 'getRoundResults']) {
    assert.equal(typeof roundModule[name], 'function', `quiz round must export ${name}`);
  }

  const questionFilename = resolve(questionPath);
  assert.ok(existsSync(questionFilename), `missing question bank: ${questionPath}`);
  const questionModule = await import(pathToFileURL(questionFilename));
  assert.ok(Array.isArray(questionModule.questions), 'question bank must export a questions array');

  return {...roundModule, questions: questionModule.questions};
}

function currentQuestion(round, questions) {
  const question = questions.find(candidate => candidate.id === round.questionIds[round.index]);
  assert.ok(question, `round references an unknown question at index ${round.index}`);
  return question;
}

function wrongChoice(question) {
  const choice = question.choices.find(candidate => candidate.id !== question.bestChoiceId);
  assert.ok(choice, `question ${question.id} must have a choice other than its best choice`);
  return choice.id;
}

function assertFiveDistinctKnownQuestions(round, questions) {
  assert.equal(round.questionIds.length, 5, 'round must draw five question IDs');
  assert.equal(new Set(round.questionIds).size, 5, 'round question IDs must be distinct');
  const knownIds = new Set(questions.map(question => question.id));
  for (const id of round.questionIds) {
    assert.ok(knownIds.has(id), `round must draw question IDs from the bank: ${id}`);
  }
}

function completeRound(round, questions, answerFor, {checkAnswer, advanceRound, getRoundResults}) {
  let state = round;
  for (let index = 0; index < round.questionIds.length; index++) {
    const question = currentQuestion(state, questions);
    state = checkAnswer(state, question, answerFor(question, index));
    assert.equal(state.phase, 'feedback', 'a valid answer must enter feedback');
    assert.equal(getRoundResults(state, questions), null, 'results must stay unavailable during feedback');
    state = advanceRound(state);
    if (state.phase !== 'summary') {
      assert.equal(state.index, index + 1, 'advancing feedback must move to the next drawn question');
      assert.equal(getRoundResults(state, questions), null, 'results must stay unavailable while answering');
    }
  }
  return state;
}

test('round draws five distinct bank questions and starts at the first question', async () => {
  const {createRound, questions} = await loadRound();
  const originalQuestions = structuredClone(questions);
  const firstDraw = createRound(questions, 5, () => 0);
  const secondDraw = createRound(questions, 5, () => 0.999);

  assertFiveDistinctKnownQuestions(firstDraw, questions);
  assertFiveDistinctKnownQuestions(secondDraw, questions);
  assert.notDeepEqual(firstDraw.questionIds, secondDraw.questionIds, 'different random inputs must affect the draw');
  assert.equal(firstDraw.index, 0);
  assert.equal(firstDraw.phase, 'answering');
  assert.deepEqual(firstDraw.answers, []);
  assert.deepEqual(questions, originalQuestions, 'creating a round must not mutate the question bank');
});

test('round rejects skip, absent, unknown, stale, and duplicate answers without changing state', async () => {
  const {createRound, checkAnswer, advanceRound, questions} = await loadRound();
  const round = createRound(questions, 5, () => 0);
  const question = currentQuestion(round, questions);
  const staleQuestion = questions.find(candidate => candidate.id !== question.id);

  assert.strictEqual(advanceRound(round), round, 'advancing without checking must not skip a question');
  assert.strictEqual(checkAnswer(round, question, null), round, 'an absent choice must be rejected');
  assert.strictEqual(checkAnswer(round, question, 'unknown-choice'), round, 'an unknown choice must be rejected');
  assert.strictEqual(
    checkAnswer(round, staleQuestion, staleQuestion.choices[0].id),
    round,
    'a choice for a question outside the current round position must be rejected'
  );

  const accepted = checkAnswer(round, question, question.bestChoiceId);
  assert.notStrictEqual(accepted, round, 'a valid current choice must create feedback state');
  assert.equal(accepted.answers.length, 1, 'a valid choice must be recorded once');
  assert.strictEqual(checkAnswer(accepted, question, question.bestChoiceId), accepted, 'a duplicate submission must be rejected');
  assert.equal(accepted.answers.length, 1, 'a duplicate submission must not append another answer');
  assert.equal(round.answers.length, 0, 'checking an answer must leave the previous state unchanged');

  const nextState = advanceRound(accepted);
  assert.equal(nextState.phase, 'answering');
  assert.equal(nextState.index, 1, 'advancing feedback must progress to the second question');
  assert.strictEqual(checkAnswer(nextState, question, question.bestChoiceId), nextState, 'a prior question must be stale after advancing');
});

test('choice markers stay hidden until checking, then identify picked and best choices', async () => {
  const {createRound, checkAnswer, choiceMarkers, questions} = await loadRound();
  const round = createRound(questions, 5, () => 0);
  const question = currentQuestion(round, questions);
  const markersBeforeCheck = choiceMarkers(round, question);

  assert.deepEqual(markersBeforeCheck.map(marker => marker.id), question.choices.map(choice => choice.id));
  assert.ok(markersBeforeCheck.every(marker => marker.picked === false && marker.best === false));

  const incorrectState = checkAnswer(round, question, wrongChoice(question));
  const incorrectMarkers = choiceMarkers(incorrectState, question);
  const pickedMarker = incorrectMarkers.find(marker => marker.picked);
  const bestMarker = incorrectMarkers.find(marker => marker.best);
  assert.ok(pickedMarker, 'checking an incorrect choice must mark the picked choice');
  assert.ok(bestMarker, 'checking an incorrect choice must mark the best choice');
  assert.notEqual(pickedMarker.id, bestMarker.id, 'an incorrect answer marks two separate choices');
  assert.equal(pickedMarker.id, wrongChoice(question));
  assert.equal(bestMarker.id, question.bestChoiceId);

  const correctRound = createRound(questions, 5, () => 0);
  const correctQuestion = currentQuestion(correctRound, questions);
  const correctState = checkAnswer(correctRound, correctQuestion, correctQuestion.bestChoiceId);
  const correctMarkers = choiceMarkers(correctState, correctQuestion);
  const correctPicked = correctMarkers.find(marker => marker.picked);
  const correctBest = correctMarkers.find(marker => marker.best);
  assert.ok(correctPicked && correctBest, 'checking a correct choice must show both markers');
  assert.equal(correctPicked.id, correctQuestion.bestChoiceId);
  assert.equal(correctBest.id, correctQuestion.bestChoiceId, 'a correct answer shows both markers on the same choice');
});

test('mixed, perfect, and all-missed summaries report exact scores and ordered missed questions', async () => {
  const {createRound, checkAnswer, advanceRound, getRoundResults, questions} = await loadRound();
  const roundApi = {checkAnswer, advanceRound, getRoundResults};

  const mixedRound = createRound(questions, 5, () => 0.999);
  assert.equal(getRoundResults(mixedRound, questions), null, 'results must remain unavailable while answering');
  const mixedIds = [...mixedRound.questionIds];
  const mixedMissed = mixedIds.filter((id, index) => index === 1 || index === 3);
  const mixedSummary = completeRound(
    mixedRound,
    questions,
    (question, index) => index === 1 || index === 3 ? wrongChoice(question) : question.bestChoiceId,
    roundApi
  );
  assert.equal(mixedSummary.phase, 'summary');
  assert.equal(mixedSummary.index, 4, 'the summary must retain the final question index');
  const mixedResults = getRoundResults(mixedSummary, questions);
  assert.deepEqual(mixedResults, {
    total: 5,
    correct: 3,
    missed: mixedMissed.map(id => questions.find(question => question.id === id))
  });
  for (const [index, question] of mixedResults.missed.entries()) {
    assert.strictEqual(question, questions.find(candidate => candidate.id === mixedMissed[index]));
  }

  const perfectRound = createRound(questions, 5, () => 0);
  const perfectSummary = completeRound(perfectRound, questions, question => question.bestChoiceId, roundApi);
  assert.deepEqual(getRoundResults(perfectSummary, questions), {total: 5, correct: 5, missed: []});

  const missedRound = createRound(questions, 5, () => 0.999);
  const expectedMissed = missedRound.questionIds.map(id => questions.find(question => question.id === id));
  const missedSummary = completeRound(missedRound, questions, question => wrongChoice(question), roundApi);
  const missedResults = getRoundResults(missedSummary, questions);
  assert.equal(missedResults.total, 5);
  assert.equal(missedResults.correct, 0);
  assert.deepEqual(missedResults.missed, expectedMissed, 'all missed questions must remain in drawn order');
  for (const [index, question] of missedResults.missed.entries()) {
    assert.strictEqual(question, expectedMissed[index], 'missed results must retain the bank question objects');
  }
});

test('starting a round after summary creates clean answering state', async () => {
  const {createRound, checkAnswer, advanceRound, getRoundResults, questions} = await loadRound();
  let completed = createRound(questions, 5, () => 0);
  for (let index = 0; index < completed.questionIds.length; index++) {
    const question = currentQuestion(completed, questions);
    completed = checkAnswer(completed, question, question.bestChoiceId);
    completed = advanceRound(completed);
  }
  assert.equal(completed.phase, 'summary');
  assert.equal(getRoundResults(completed, questions).correct, 5);

  const restarted = createRound(questions, 5, () => 0.999);
  assert.notStrictEqual(restarted, completed);
  assert.equal(restarted.index, 0);
  assert.equal(restarted.phase, 'answering');
  assert.deepEqual(restarted.answers, []);
  assert.notStrictEqual(restarted.answers, completed.answers, 'a new round must have independent answer state');
  assertFiveDistinctKnownQuestions(restarted, questions);
  assert.equal(getRoundResults(restarted, questions), null);
});
