export function createRound(questions, size, random = Math.random) {
  if (!Array.isArray(questions) || !Number.isInteger(size) || size < 1 || size > questions.length) {
    throw new RangeError('Round size must fit the question bank');
  }
  if (typeof random !== 'function') throw new TypeError('Round random source must be a function');

  const shuffled = [...questions];
  for (let index = 0; index < size; index++) {
    const remaining = shuffled.length - index;
    const sample = random();
    if (!Number.isFinite(sample) || sample < 0 || sample >= 1) {
      throw new RangeError('Round random source must return a value from 0 to less than 1');
    }
    const selected = index + Math.floor(sample * remaining);
    [shuffled[index], shuffled[selected]] = [shuffled[selected], shuffled[index]];
  }

  return {
    questionIds: shuffled.slice(0, size).map(question => question.id),
    index: 0,
    phase: 'answering',
    answers: []
  };
}

export function checkAnswer(round, question, choiceId) {
  if (!round || round.phase !== 'answering' || !question || !Array.isArray(question.choices)) return round;
  if (round.questionIds?.[round.index] !== question.id || round.answers?.length !== round.index) return round;
  if (!question.choices.some(choice => choice.id === choiceId)) return round;

  return {
    ...round,
    phase: 'feedback',
    answers: [...round.answers, choiceId]
  };
}

export function advanceRound(round) {
  if (!round || round.phase !== 'feedback' || !Array.isArray(round.questionIds)) return round;
  if (typeof round.answers?.[round.index] !== 'string') return round;

  const lastIndex = round.questionIds.length - 1;
  if (round.index >= lastIndex) return {...round, phase: 'summary'};
  return {...round, index: round.index + 1, phase: 'answering'};
}

export function choiceMarkers(round, question) {
  const answer = round?.phase === 'feedback' && round.questionIds?.[round.index] === question?.id
    ? round.answers[round.index]
    : null;
  return (question?.choices ?? []).map(choice => ({
    id: choice.id,
    picked: answer === choice.id,
    best: answer !== null && choice.id === question.bestChoiceId
  }));
}

export function getRoundResults(round, questions) {
  if (!round || round.phase !== 'summary' || !Array.isArray(questions)) return null;

  const bank = new Map(questions.map(question => [question.id, question]));
  const missed = [];
  let correct = 0;
  for (const [index, id] of round.questionIds.entries()) {
    const question = bank.get(id);
    const answer = round.answers[index];
    if (question && answer === question.bestChoiceId) correct++;
    else if (question) missed.push(question);
  }

  return {total: round.questionIds.length, correct, missed};
}
