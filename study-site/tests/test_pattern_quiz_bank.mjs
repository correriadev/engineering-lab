import assert from 'node:assert/strict';
import {existsSync, readFileSync} from 'node:fs';
import {test} from 'node:test';
import {resolve} from 'node:path';
import {pathToFileURL} from 'node:url';

const questionPath = 'quiz-questions.js';
const cataloguePath = 'data/catalogue.json';
const expectedSlugs = [
  'transactional-outbox',
  'backpressure',
  'optimistic-offline-lock',
  'observer',
  'builder',
  'value-object',
  'strategy',
  'specification',
  'adapter',
  'tolerant-reader',
  'microservices-idempotent-consumer',
  'circuit-breaker'
];
const slugPattern = /^[a-z0-9]+(?:-[a-z0-9]+)*$/;
const catalogue = JSON.parse(readFileSync(cataloguePath, 'utf8'));

async function loadQuestionBank() {
  const filename = resolve(questionPath);
  assert.ok(existsSync(filename), `missing production behavior: ${questionPath}`);

  const module = await import(pathToFileURL(filename));
  assert.ok(Array.isArray(module.questions), 'question bank must export a questions array');
  assert.equal(typeof module.bankRevision, 'number', 'question bank must export bankRevision');
  assert.equal(typeof module.roundSize, 'number', 'question bank must export roundSize');
  assert.equal(typeof module.isValidQuestionBank, 'function', 'question bank must export isValidQuestionBank');
  return module;
}

function assertBasicQuestionShape(questions) {
  assert.equal(questions.length, 12, 'quiz bank must contain exactly twelve questions');
  assert.deepEqual(
    questions.map(question => question.slug).sort(),
    [...expectedSlugs].sort(),
    'quiz bank must use the exact published lesson slug set'
  );

  const questionIds = new Set();
  const questionSlugs = new Set();
  for (const question of questions) {
    assert.ok(question && typeof question === 'object' && !Array.isArray(question));
    for (const field of ['id', 'title', 'problem', 'pattern', 'slug', 'bestChoiceId']) {
      assert.equal(typeof question[field], 'string', `${field} must be a string`);
      assert.ok(question[field].trim(), `${field} must not be blank`);
    }
    assert.match(question.id, slugPattern, 'question IDs must be kebab-case');
    assert.match(question.slug, slugPattern, 'lesson slugs must be kebab-case');
    assert.equal(question.id, question.slug, 'stable question IDs must match their canonical lesson slugs');
    assert.ok(!questionIds.has(question.id), `duplicate question ID: ${question.id}`);
    assert.ok(!questionSlugs.has(question.slug), `duplicate lesson slug: ${question.slug}`);
    questionIds.add(question.id);
    questionSlugs.add(question.slug);

    assert.ok(Array.isArray(question.choices), `${question.id} must have a choices array`);
    assert.equal(question.choices.length, 3, `${question.id} must have exactly three choices`);
    const choiceIds = new Set();
    const labels = new Set();
    for (const choice of question.choices) {
      assert.ok(choice && typeof choice === 'object' && !Array.isArray(choice));
      for (const field of ['id', 'label', 'explanation']) {
        assert.equal(typeof choice[field], 'string', `${question.id} choice ${field} must be a string`);
        assert.ok(choice[field].trim(), `${question.id} choice ${field} must not be blank`);
      }
      assert.ok(!choiceIds.has(choice.id), `${question.id} has duplicate choice ID: ${choice.id}`);
      assert.ok(!labels.has(choice.label), `${question.id} has duplicate alternatives`);
      choiceIds.add(choice.id);
      labels.add(choice.label);
    }
    assert.ok(choiceIds.has(question.bestChoiceId), `${question.id} must identify one best choice`);
  }
}

test('quiz bank slugs exist in the published catalogue with matching lesson names', async () => {
  const module = await loadQuestionBank();
  assertBasicQuestionShape(module.questions);

  for (const question of module.questions) {
    const lesson = catalogue.find(entry => entry.slug === question.slug);
    assert.ok(lesson, `missing published lesson for ${question.slug}`);
    assert.equal(question.pattern, lesson.name, `pattern name does not match ${question.slug}`);
  }
});

test('quiz bank exports a valid revision and a five-question round', async () => {
  const module = await loadQuestionBank();
  assertBasicQuestionShape(module.questions);
  assert.ok(Number.isInteger(module.bankRevision) && module.bankRevision > 0, 'bankRevision must be a positive integer');
  assert.equal(module.roundSize, 5, 'roundSize must be five');
});

test('validator accepts valid banks of five or more questions', async () => {
  const {questions, bankRevision, roundSize, isValidQuestionBank} = await loadQuestionBank();
  const fullBank = {questions, bankRevision, roundSize};
  assert.equal(isValidQuestionBank(fullBank), true);
  assert.equal(isValidQuestionBank({...fullBank, questions: questions.slice(0, 5)}), true);
  assert.equal(isValidQuestionBank({...fullBank, questions: questions.slice(0, 6)}), true);
});

test('validator rejects undersized banks, duplicate identities, and malformed questions', async () => {
  const {questions, bankRevision, roundSize, isValidQuestionBank} = await loadQuestionBank();
  const validBank = {questions, bankRevision, roundSize};
  const invalidCases = [
    ['fewer than five questions', bank => { bank.questions = bank.questions.slice(0, 4); }],
    ['duplicate question ID', bank => { bank.questions[1].id = bank.questions[0].id; }],
    ['duplicate lesson slug', bank => { bank.questions[1].slug = bank.questions[0].slug; }],
    ['blank question title', bank => { bank.questions[0].title = '  '; }],
    ['malformed question field', bank => { delete bank.questions[0].pattern; }],
    ['wrong choice count', bank => { bank.questions[0].choices.pop(); }],
    ['duplicate choice ID', bank => { bank.questions[0].choices[1].id = bank.questions[0].choices[0].id; }],
    ['duplicate alternative label', bank => { bank.questions[0].choices[1].label = bank.questions[0].choices[0].label; }],
    ['absent explanation', bank => { delete bank.questions[0].choices[0].explanation; }],
    ['blank explanation', bank => { bank.questions[0].choices[0].explanation = '  '; }],
    ['invalid best choice ID', bank => { bank.questions[0].bestChoiceId = 'missing-choice'; }],
    ['nonpositive revision', bank => { bank.bankRevision = 0; }],
    ['wrong round size', bank => { bank.roundSize = 4; }]
  ];

  for (const [label, mutate] of invalidCases) {
    const bank = structuredClone(validBank);
    mutate(bank);
    assert.equal(isValidQuestionBank(bank), false, `validator must reject ${label}`);
  }
});
