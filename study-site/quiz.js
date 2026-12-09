import {lessonHref} from './catalogue.js?v=2';
import {advanceRound, checkAnswer, choiceMarkers, createRound, getRoundResults} from './quiz-round.js';
import {loadRound, saveRound} from './quiz-session.js?v=7';

const round = document.querySelector('#quiz-round');
const unavailable = document.querySelector('#quiz-unavailable');
const progress = document.querySelector('#quiz-progress');
const progressBar = document.querySelector('#quiz-progress-bar');
const problemTitle = document.querySelector('#problem-title');
const problemText = document.querySelector('#problem-text');
const form = document.querySelector('#quiz-form');
const options = document.querySelector('#quiz-options');
const choices = document.querySelector('#quiz-choices');
const check = document.querySelector('#check-answer');
const next = document.querySelector('#next-question');
const feedback = document.querySelector('#quiz-feedback');
const feedbackTitle = document.querySelector('#feedback-title');
const answerStatus = document.querySelector('#answer-status');
const answerExplanation = document.querySelector('#answer-explanation');
const choiceExplanation = document.querySelector('#choice-explanation');
const lesson = document.querySelector('#quiz-lesson');
const summary = document.querySelector('#quiz-summary');
const summaryTitle = document.querySelector('#summary-title');
const summaryMessage = document.querySelector('#summary-message');
const review = document.querySelector('#quiz-review');
const reviewLinks = document.querySelector('#review-links');
const restart = document.querySelector('#restart-quiz');

let questions = [];
let roundSize = 0;
let bankRevision = null;
let roundState = null;

function createChoice(choice, marker, answered) {
  const label = document.createElement('label');
  label.className = 'quiz-choice';
  if (marker.best) label.dataset.result = 'correct';
  else if (marker.picked) label.dataset.result = 'incorrect';

  const radio = document.createElement('input');
  radio.type = 'radio';
  radio.name = 'solution';
  radio.value = choice.id;
  radio.required = true;
  radio.checked = marker.picked;

  const text = document.createElement('span');
  text.textContent = choice.label;
  label.append(radio, text);

  if (answered && (marker.picked || marker.best)) {
    const notes = document.createElement('span');
    notes.className = 'quiz-choice-notes';
    if (marker.picked) notes.append(createChoiceNote('picked', 'Your choice'));
    if (marker.best) notes.append(createChoiceNote('best', 'Best choice'));
    label.append(notes);
  }
  return label;
}

function createChoiceNote(kind, text) {
  const note = document.createElement('span');
  note.className = 'quiz-choice-note';
  note.dataset.kind = kind;
  note.textContent = text;
  return note;
}

function render(focus = null) {
  if (!roundState) return;
  if (roundState.phase === 'summary') {
    renderSummary();
    if (focus === 'summary') summaryTitle.focus();
    return;
  }

  const question = questions.find(candidate => candidate.id === roundState.questionIds[roundState.index]);
  const answered = roundState.phase === 'feedback';
  const markers = choiceMarkers(roundState, question);
  const selectedId = answered ? roundState.answers[roundState.index] : null;
  const selectedChoice = question.choices.find(choice => choice.id === selectedId);
  const bestChoice = question.choices.find(choice => choice.id === question.bestChoiceId);

  progress.textContent = `Question ${roundState.index + 1} of ${roundState.questionIds.length}`;
  progressBar.max = roundState.questionIds.length;
  progressBar.value = roundState.index + 1;
  problemTitle.textContent = question.title;
  problemText.textContent = question.problem;
  choices.replaceChildren(...question.choices.map((choice, index) => createChoice(choice, markers[index], answered)));
  options.disabled = answered;
  feedback.hidden = !answered;
  check.hidden = answered;
  next.hidden = !answered;
  next.textContent = roundState.index + 1 < roundState.questionIds.length ? 'Next problem' : 'See results';
  round.hidden = false;
  summary.hidden = true;

  if (answered) {
    const correct = selectedId === question.bestChoiceId;
    answerStatus.textContent = correct ? 'Correct' : 'Not quite';
    feedbackTitle.textContent = question.pattern;
    answerExplanation.textContent = `Best choice. ${bestChoice.explanation}`;
    choiceExplanation.textContent = correct ? '' : `Your choice. ${selectedChoice.explanation}`;
    choiceExplanation.hidden = correct;
    lesson.href = lessonHref(question);
    lesson.textContent = `Open the ${question.pattern} lesson`;
  }

  if (focus === 'problem') problemTitle.focus();
  if (focus === 'feedback') feedbackTitle.focus();
}

function renderSummary() {
  const results = getRoundResults(roundState, questions);
  if (!results) return;

  summaryTitle.textContent = `${results.correct} of ${results.total} correct`;
  summaryMessage.textContent = results.missed.length
    ? 'Review the lessons for the problems you missed.'
    : 'You got every problem right.';
  reviewLinks.replaceChildren(...results.missed.map(question => {
    const item = document.createElement('li');
    const link = document.createElement('a');
    link.href = lessonHref(question);
    link.textContent = question.pattern;
    item.append(link);
    return item;
  }));
  review.hidden = results.missed.length === 0;
  round.hidden = true;
  summary.hidden = false;
}

form.addEventListener('submit', event => {
  event.preventDefault();
  if (!roundState || roundState.phase !== 'answering') return;

  const selected = new FormData(form).get('solution');
  const question = questions.find(candidate => candidate.id === roundState.questionIds[roundState.index]);
  const nextState = checkAnswer(roundState, question, selected);
  if (nextState === roundState) return;
  roundState = nextState;
  saveRound(roundState, bankRevision);
  render('feedback');
});

next.addEventListener('click', () => {
  if (!roundState || roundState.phase !== 'feedback') return;
  roundState = advanceRound(roundState);
  saveRound(roundState, bankRevision);
  render(roundState.phase === 'summary' ? 'summary' : 'problem');
});

restart.addEventListener('click', () => {
  roundState = createRound(questions, roundSize);
  saveRound(roundState, bankRevision);
  render('problem');
});

async function startQuiz() {
  try {
    const bank = await import('./quiz-questions.js?v=7');
    if (!bank.isValidQuestionBank(bank)) throw new Error('Question bank is invalid');
    questions = bank.questions;
    roundSize = bank.roundSize;
    bankRevision = bank.bankRevision;
    roundState = loadRound(bank) ?? createRound(questions, roundSize);
    saveRound(roundState, bankRevision);
    render();
  } catch {
    round.hidden = true;
    summary.hidden = true;
    unavailable.hidden = false;
  }
}

startQuiz();
