const slugPattern = /^[a-z0-9]+(?:-[a-z0-9]+)*$/;

export const bankRevision = 1;
export const roundSize = 5;

export const questions = [
  {
    id: 'transactional-outbox',
    title: 'Recover an instruction after a crash',
    problem: 'A payment service provider must never publish an instruction for a payment whose database transaction rolls back. After an instant payment commits, the process can exit before publishing its settlement instruction. After restart, a worker must find the instruction for every committed payment.',
    pattern: 'Transactional Outbox',
    slug: 'transactional-outbox',
    bestChoiceId: 'commit-payment-and-pending-message',
    choices: [
      {
        id: 'publish-before-commit',
        label: 'Publish the instruction first, then commit the payment.',
        explanation: 'The broker can receive an instruction for a payment whose database write later rolls back.'
      },
      {
        id: 'commit-payment-and-pending-message',
        label: 'Commit the payment and a pending message together, then let a worker publish it.',
        explanation: 'A single transaction stores the payment and its pending message. The worker can read that message after a restart.'
      },
      {
        id: 'use-in-memory-retry-queue',
        label: 'Commit the payment, then add the instruction to an in-memory retry queue.',
        explanation: 'A restart discards the in-memory queue, leaving the committed payment without a recoverable instruction.'
      }
    ]
  },
  {
    id: 'backpressure',
    title: 'Handle a paused reconciliation worker',
    problem: 'A parser reads statement rows faster than the reconciliation worker can process them. Memory is limited, and every row must reach the worker even when it pauses.',
    pattern: 'Backpressure',
    slug: 'backpressure',
    bestChoiceId: 'bounded-queue-and-pause-parser',
    choices: [
      {
        id: 'bounded-queue-and-pause-parser',
        label: 'Use a bounded queue and pause the parser until the worker frees a slot.',
        explanation: 'The queue limits how many rows wait in memory. The parser resumes when capacity returns, so every row can reach reconciliation.'
      },
      {
        id: 'use-unbounded-queue',
        label: 'Give the parser an unbounded queue so it can finish reading before the worker catches up.',
        explanation: 'The queue grows with the unread workload while the worker is paused, so pending rows can exhaust memory.'
      },
      {
        id: 'discard-when-full',
        label: 'When the queue is full, discard the next row and keep reading.',
        explanation: 'Discarding a row leaves a gap in the reconciliation input.'
      }
    ]
  },
  {
    id: 'optimistic-offline-lock',
    title: 'Protect a balance from a stale write',
    problem: 'Two workers each read a balance of 10,000 cents and try to reserve 8,000 cents. One reservation commits first. The second worker must detect that its snapshot is stale.',
    pattern: 'Optimistic Offline Lock',
    slug: 'optimistic-offline-lock',
    bestChoiceId: 'save-only-if-version-matches',
    choices: [
      {
        id: 'write-from-original-snapshot',
        label: 'Let each worker write the balance it calculated from its original snapshot.',
        explanation: 'Both workers used the same starting balance. The later write can overwrite the balance from the first reservation.'
      },
      {
        id: 'read-again-without-condition',
        label: 'Read the balance once more before saving, then update it without a condition.',
        explanation: 'Another worker can commit between the last read and the write, so the same race remains.'
      },
      {
        id: 'save-only-if-version-matches',
        label: 'Save only if the stored version matches the snapshot. Reload if it changed.',
        explanation: 'The version check and update happen together. The first reservation advances the version, so the stale second write fails and must be re-evaluated.'
      }
    ]
  },
  {
    id: 'observer',
    title: 'Change who receives an order update',
    problem: 'The order module sends updates to Email and SMS. Operators need to switch from SMS to Push while orders keep running. Active channels must receive each update as it is published.',
    pattern: 'Observer',
    slug: 'observer',
    bestChoiceId: 'publish-to-current-subscribers',
    choices: [
      {
        id: 'hard-code-channel-calls',
        label: 'Keep an explicit Email, SMS, and Push call in the order module.',
        explanation: 'The delivery list stays wired into the publisher, so changing who receives an event requires modifying that list.'
      },
      {
        id: 'publish-to-current-subscribers',
        label: 'Let channels subscribe or unsubscribe while the order module publishes one event.',
        explanation: 'An operator can remove SMS and add Push through subscriptions. The publisher emits the same update, and only the current subscribers receive it.'
      },
      {
        id: 'poll-order-status',
        label: 'Have every channel poll the most recent order status on its own timer.',
        explanation: 'A channel can miss an update when multiple events occur between polls. Polling a status snapshot loses the event-by-event delivery the problem calls for.'
      }
    ]
  },
  {
    id: 'builder',
    title: 'Keep issued receipts independent',
    problem: 'A receipt builder adds the note “first” and issues a receipt. The same builder then adds “second” for a later payment. The first receipt must keep only the notes it had when it was issued.',
    pattern: 'Builder',
    slug: 'builder',
    bestChoiceId: 'snapshot-notes-when-building',
    choices: [
      {
        id: 'snapshot-notes-when-building',
        label: 'Give each built receipt its own snapshot of the notes.',
        explanation: 'The first receipt keeps the notes present when it was built, even after the builder is reused for another payment.'
      },
      {
        id: 'share-builder-notes',
        label: 'Let each receipt retain the builder’s mutable notes list.',
        explanation: 'Adding “second” to the reused builder also changes the notes visible on the first receipt.'
      },
      {
        id: 'rebuild-receipt-on-read',
        label: 'Rebuild the first receipt from the current builder whenever it is read.',
        explanation: 'The later note is included when the receipt is read, so its contents no longer match what was issued.'
      }
    ]
  },
  {
    id: 'value-object',
    title: 'Treat normalized account IDs as equal',
    problem: 'Two requests identify the same account as “ account-a ” and “ACCOUNT-A”. A set of account references must store one identity for both requests.',
    pattern: 'Value Object',
    slug: 'value-object',
    bestChoiceId: 'normalize-before-value-equality',
    choices: [
      {
        id: 'compare-raw-identifiers',
        label: 'Compare and hash the original account ID strings exactly as received.',
        explanation: 'Whitespace and casing differ, so the two requests become separate set entries for the same account.'
      },
      {
        id: 'trim-without-case-normalization',
        label: 'Trim surrounding whitespace but preserve the original casing for equality.',
        explanation: 'The space is removed, but “account-a” and “ACCOUNT-A” still compare as different identities.'
      },
      {
        id: 'normalize-before-value-equality',
        label: 'Normalize the account ID before value equality and hashing.',
        explanation: 'Both inputs become the same canonical identity, so equality and hashing place them in one set entry.'
      }
    ]
  },
  {
    id: 'strategy',
    title: 'Select one holiday authorization policy',
    problem: 'The API and portal call the same authorization service. A business-day profile allows reservations up to 10,000 cents, while a new holiday profile allows up to 2,000 cents. Both entry points must pick up the new profile without adding profile-specific logic to either handler.',
    pattern: 'Strategy',
    slug: 'strategy',
    bestChoiceId: 'select-policy-in-shared-service',
    choices: [
      {
        id: 'add-holiday-check-to-each-client',
        label: 'Add a holiday amount check separately to each API and portal handler.',
        explanation: 'If either entry point misses its copied holiday check, that handler continues allowing 10,000 cents while the other applies the 2,000-cent limit.'
      },
      {
        id: 'select-policy-in-shared-service',
        label: 'Select the complete authorization policy centrally and give it to the shared service.',
        explanation: 'Both callers use the same selected 2,000-cent holiday policy, so the authorization rule cannot drift between handlers.'
      },
      {
        id: 'apply-caller-specific-limit',
        label: 'Keep the 10,000-cent shared limit and let each caller override its own result.',
        explanation: 'Each caller must still implement the holiday exception, leaving the same policy mismatch possible.'
      }
    ]
  },
  {
    id: 'specification',
    title: 'Reuse the inclusive amount rule',
    problem: 'The API and settlement worker must both accept payments up to and including 8,000 cents, and reject larger amounts. If the boundary changes, one update to the rule must take effect in both paths.',
    pattern: 'Specification',
    slug: 'specification',
    bestChoiceId: 'share-inclusive-specification',
    choices: [
      {
        id: 'share-inclusive-specification',
        label: 'Use one shared specification that accepts amounts less than or equal to 8,000 cents.',
        explanation: 'The API and worker reuse the same inclusive predicate, so an 8,000-cent payment is accepted consistently.'
      },
      {
        id: 'use-strict-less-than-rule',
        label: 'Use a strict less-than comparison against 8,000 cents in both places.',
        explanation: 'The boundary amount of exactly 8,000 cents is rejected even though the rule includes it.'
      },
      {
        id: 'duplicate-api-and-worker-rules',
        label: 'Write the amount comparison independently in the API and worker.',
        explanation: 'One copy can later change without the other, allowing the same payment to pass one check and fail the other.'
      }
    ]
  },
  {
    id: 'adapter',
    title: 'Translate participant status codes explicitly',
    problem: 'A participant returns SET for a settled payment, REJ for a rejected payment, or a new code such as REV2. The application must not treat an unknown code as a known outcome.',
    pattern: 'Adapter',
    slug: 'adapter',
    bestChoiceId: 'map-known-codes-and-preserve-unknown',
    choices: [
      {
        id: 'map-unrecognized-to-settled',
        label: 'Map every code other than REJ to Settled.',
        explanation: 'A new code such as REV2 is silently reported as a successful settlement.'
      },
      {
        id: 'map-all-unrecognized-to-rejected',
        label: 'Map every code other than SET to Rejected.',
        explanation: 'An unfamiliar outcome is reported as a confirmed rejection, hiding the fact that it needs interpretation.'
      },
      {
        id: 'map-known-codes-and-preserve-unknown',
        label: 'Map SET and REJ explicitly, and represent every other code as Unknown.',
        explanation: 'Known provider values become the matching domain outcomes, while a new value remains visibly unclassified.'
      }
    ]
  },
  {
    id: 'tolerant-reader',
    title: 'Read an expanded participant response',
    problem: 'A participant response contains identity E1, amount, status, and a new optional field. The reader must continue accepting added fields but must reject a response with no identity.',
    pattern: 'Tolerant Reader',
    slug: 'tolerant-reader',
    bestChoiceId: 'ignore-extras-require-identity',
    choices: [
      {
        id: 'reject-unknown-fields',
        label: 'Reject the response whenever it contains a field the reader does not recognize.',
        explanation: 'The newly added optional field breaks an older reader even though its required data is still present.'
      },
      {
        id: 'ignore-extras-require-identity',
        label: 'Ignore added fields while requiring the response identity.',
        explanation: 'The reader accepts the expanded response and still rejects a payload that cannot identify its payment.'
      },
      {
        id: 'infer-missing-identity',
        label: 'Accept a response with no identity if its amount and status are present.',
        explanation: 'Without identity, the application cannot safely associate the participant result with a payment.'
      }
    ]
  },
  {
    id: 'microservices-idempotent-consumer',
    title: 'Make a redelivered debit idempotent',
    problem: 'A settlement event E1 can be delivered more than once. The consumer must debit the payment once and remember the event so a restarted consumer can recognize a retry.',
    pattern: 'Microservices Idempotent Consumer',
    slug: 'microservices-idempotent-consumer',
    bestChoiceId: 'commit-debit-and-inbox-together',
    choices: [
      {
        id: 'record-inbox-before-debit',
        label: 'Commit the inbox marker first, then debit the payment in a second transaction.',
        explanation: 'A crash between commits leaves a marker without a debit, so a retry is skipped and the financial effect is lost.'
      },
      {
        id: 'debit-before-inbox-marker',
        label: 'Commit the debit first, then write the inbox marker in a second transaction.',
        explanation: 'A crash after the debit but before the marker lets a redelivery debit the payment again.'
      },
      {
        id: 'commit-debit-and-inbox-together',
        label: 'Commit the debit and inbox marker in the same database transaction.',
        explanation: 'The effect and deduplication record either both commit or both roll back, so a retry cannot split their outcomes.'
      }
    ]
  },
  {
    id: 'circuit-breaker',
    title: 'Stop requests to a failing partner',
    problem: 'A partner call fails and opens a circuit with a five-second cooldown. Requests during cooldown must not reach the partner. After cooldown, allow one probe. Resume normal calls only after that probe succeeds.',
    pattern: 'Circuit Breaker',
    slug: 'circuit-breaker',
    bestChoiceId: 'block-during-cooldown-then-probe',
    choices: [
      {
        id: 'block-during-cooldown-then-probe',
        label: 'Fail fast during cooldown, allow one probe after it expires, and resume normal calls only if the probe succeeds.',
        explanation: 'The partner receives no requests while the circuit is open. One probe checks recovery, and a failed probe leaves normal traffic blocked.'
      },
      {
        id: 'retry-partner-during-cooldown',
        label: 'Retry the partner on every request during the five-second cooldown.',
        explanation: 'Each incoming request still reaches the failing dependency, adding load while it has not recovered.'
      },
      {
        id: 'allow-all-calls-after-timer',
        label: 'Resume normal traffic as soon as the timer expires, without waiting for a probe to succeed.',
        explanation: 'The partner may still be failing, so regular traffic can resume before its health has been confirmed.'
      }
    ]
  }
];

export function isValidQuestionBank(bank) {
  try {
    if (!bank || typeof bank !== 'object' || Array.isArray(bank)) return false;
    if (!Number.isInteger(bank.bankRevision) || bank.bankRevision <= 0) return false;
    if (bank.roundSize !== roundSize || !Array.isArray(bank.questions) || bank.questions.length < 5) return false;

    const questionIds = new Set();
    const slugs = new Set();
    for (const question of bank.questions) {
      if (!question || typeof question !== 'object' || Array.isArray(question)) return false;
      for (const field of ['id', 'title', 'problem', 'pattern', 'slug', 'bestChoiceId']) {
        if (typeof question[field] !== 'string' || !question[field].trim()) return false;
      }
      if (!slugPattern.test(question.id) || !slugPattern.test(question.slug) || question.id !== question.slug) return false;
      if (questionIds.has(question.id) || slugs.has(question.slug)) return false;
      questionIds.add(question.id);
      slugs.add(question.slug);

      if (!Array.isArray(question.choices) || question.choices.length !== 3) return false;
      const choiceIds = new Set();
      const labels = new Set();
      for (const choice of question.choices) {
        if (!choice || typeof choice !== 'object' || Array.isArray(choice)) return false;
        for (const field of ['id', 'label', 'explanation']) {
          if (typeof choice[field] !== 'string' || !choice[field].trim()) return false;
        }
        if (!slugPattern.test(choice.id) || choiceIds.has(choice.id)) return false;
        const normalizedLabel = choice.label.trim().toLowerCase();
        if (labels.has(normalizedLabel)) return false;
        choiceIds.add(choice.id);
        labels.add(normalizedLabel);
      }
      if (!choiceIds.has(question.bestChoiceId)) return false;
    }
    return true;
  } catch {
    return false;
  }
}
