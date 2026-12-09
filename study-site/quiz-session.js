export const quizSessionKey = 'instant-payment-pattern-quiz:v1';
// Rounds from the previous release are stored under this key.
const previousQuizSessionKey = 'pix-pattern-quiz:v1';

const roundKeys = ['questionIds', 'index', 'phase', 'answers'];
const envelopeKeys = ['formatVersion', 'bankRevision', 'round'];

function hasExactKeys(value, keys) {
  return value !== null && typeof value === 'object' && !Array.isArray(value)
    && Object.keys(value).length === keys.length
    && keys.every(key => Object.hasOwn(value, key));
}

function isRound(round) {
  if (!hasExactKeys(round, roundKeys)
      || !Array.isArray(round.questionIds)
      || round.questionIds.length !== 5
      || round.questionIds.some(id => typeof id !== 'string' || id.length === 0)
      || new Set(round.questionIds).size !== 5
      || !Number.isInteger(round.index)
      || round.index < 0
      || round.index >= 5
      || !['answering', 'feedback', 'summary'].includes(round.phase)
      || !Array.isArray(round.answers)
      || round.answers.some(id => typeof id !== 'string' || id.length === 0)) return false;

  if (round.phase === 'answering') return round.answers.length === round.index;
  if (round.phase === 'feedback') return round.answers.length === round.index + 1;
  return round.index === 4 && round.answers.length === 5;
}

function isCompatibleBank(bank) {
  return bank !== null && typeof bank === 'object'
    && Array.isArray(bank.questions)
    && bank.roundSize === 5
    && Number.isInteger(bank.bankRevision);
}

export function loadRound(bank, getStorage = () => window.sessionStorage) {
  try {
    if (!isCompatibleBank(bank)) return null;
    const storage = getStorage();
    const stored = storage.getItem(quizSessionKey) ?? storage.getItem(previousQuizSessionKey);
    if (typeof stored !== 'string') return null;

    const envelope = JSON.parse(stored);
    if (!hasExactKeys(envelope, envelopeKeys)
        || envelope.formatVersion !== 1
        || envelope.bankRevision !== bank.bankRevision
        || !isRound(envelope.round)) return null;

    const questions = new Map(bank.questions.map(question => [question.id, question]));
    for (const [index, answer] of envelope.round.answers.entries()) {
      const question = questions.get(envelope.round.questionIds[index]);
      if (!question || !Array.isArray(question.choices)
          || !question.choices.some(choice => choice.id === answer)) return null;
    }
    if (envelope.round.questionIds.some(id => !questions.has(id))) return null;
    return envelope.round;
  } catch {
    return null;
  }
}

export function saveRound(round, bankRevision, getStorage = () => window.sessionStorage) {
  try {
    if (!Number.isInteger(bankRevision) || !isRound(round)) return false;
    const envelope = JSON.stringify({formatVersion: 1, bankRevision, round});
    getStorage().setItem(quizSessionKey, envelope);
    return true;
  } catch {
    return false;
  }
}
