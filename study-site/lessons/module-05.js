import {tracedExperiment} from '../simulation.js?v=9';

const channels = [
  {id: 'email', label: 'Email'},
  {id: 'sms', label: 'SMS'},
  {id: 'push', label: 'Push'}
];
const publisher = {id: 'publisher', label: 'Order publisher'};
const fixedList = {id: 'fixed-list', label: 'Hard-coded channel list'};
const subscriptions = {id: 'subscriptions', label: 'Subscriptions'};
const fixedChannels = channels.slice(0, 2);

const notificationChannels = tracedExperiment({
  id: 'notification-channels',
  title: 'Switch notification channels',
  action: 'Publish an order update',
  controls: channels.map(channel => ({...channel, initial: channel.id !== 'push'})),
  initial: {state: {recipients: []}, result: 'Ready to publish an order update.'},
  branches: {
    counterexample: {
      nodes: [publisher, fixedList, ...fixedChannels],
      edges: [
        {id: 'fixed-dispatch', from: 'publisher', to: 'fixed-list', label: 'Use the same list on every publish'},
        ...fixedChannels.map(({id, label}) => ({
          id: `fixed-${id}`, from: 'fixed-list', to: id, label: `Call ${label} directly`
        }))
      ],
      trace(state) {
        state.recipients = fixedChannels.map(channel => channel.label);
        return {
          state,
          frames: [
            {activeNodes: ['publisher', 'fixed-list'], activeEdges: ['fixed-dispatch'], result: 'The publisher uses its hard-coded channel list.'},
            {activeNodes: ['fixed-list', 'email', 'sms'], activeEdges: ['fixed-email', 'fixed-sms'], result: 'Email and SMS receive the update regardless of the selected channels.'}
          ],
          result: 'Delivered to Email and SMS through fixed calls.'
        };
      }
    },
    reference: {
      nodes: [publisher, subscriptions, ...channels],
      edges: [
        {id: 'publish', from: 'publisher', to: 'subscriptions', label: 'Publish one order event'},
        ...channels.map(({id, label}) => ({
          id: `subscription-${id}`, from: 'subscriptions', to: id, label: `Notify ${label} if subscribed`
        }))
      ],
      trace(state, input) {
        const selected = channels.filter(channel => input[channel.id]);
        state.recipients = selected.map(channel => channel.label);
        const recipients = state.recipients.join(' and ');
        return {
          state,
          frames: [
            {activeNodes: ['publisher', 'subscriptions'], activeEdges: ['publish'], result: 'The publisher emits one event. The subscription list determines its recipients.'},
            {
              activeNodes: ['subscriptions', ...selected.map(channel => channel.id)],
              activeEdges: selected.map(channel => `subscription-${channel.id}`),
              result: recipients
                ? `The event reaches ${recipients} through the selected subscriptions.`
                : 'There are no active subscriptions, so the event reaches no channel.'
            }
          ],
          result: recipients ? `Delivered to ${recipients} through subscriptions.` : 'No subscribers received the event.'
        };
      }
    }
  }
});

const settlementNodes = [
  {id: 'event', label: 'Settlement event'},
  {id: 'dispatcher', label: 'Observer dispatcher'},
  {id: 'optional', label: 'Optional observer'},
  {id: 'projection', label: 'Balance projection'}
];

const settlementFailure = tracedExperiment({
  id: 'settlement-failure',
  title: 'Keep optional observer failures isolated',
  action: 'Settle a payment and notify an optional observer',
  controls: [{id: 'failOptional', label: 'Make the optional observer fail', initial: false}],
  initial: {state: {availableCents: 10000, failures: []}, result: 'Settlement is ready.'},
  branches: {
    counterexample: {
      nodes: settlementNodes.map(node => node.id === 'dispatcher' ? {...node, label: 'Direct callback chain'} : node),
      edges: [
        {id: 'start-chain', from: 'event', to: 'dispatcher', label: 'Invoke the callback chain'},
        {id: 'direct-observer', from: 'dispatcher', to: 'optional', label: 'Call the first observer'},
        {id: 'direct-projection', from: 'dispatcher', to: 'projection', label: 'Call the following observer'},
        {id: 'blocked-projection', from: 'dispatcher', to: 'projection', label: 'Exception prevents projection', blocked: true}
      ],
      trace(state, {failOptional}) {
        if (failOptional) state.failures.push('Optional observer aborted the direct callback chain.');
        else state.availableCents = 2000;
        return {
          state,
          frames: [
            {activeNodes: ['event', 'dispatcher'], activeEdges: ['start-chain'], result: 'The event enters the direct callback chain.'},
            {activeNodes: ['dispatcher', 'optional'], activeEdges: ['direct-observer'], result: failOptional
              ? 'The first observer throws. The chain propagates its exception.'
              : 'The first observer returns and the chain can continue.'},
            {
              activeNodes: failOptional ? ['dispatcher'] : ['dispatcher', 'projection'],
              activeEdges: [failOptional ? 'blocked-projection' : 'direct-projection'],
              result: failOptional ? 'Projection never receives the event. Available balance stays at 10,000 cents.'
                : 'The projection applies the settlement and displays 2,000 cents available.'
            }
          ],
          result: failOptional
            ? 'Settlement callback failed before projection. Available balance: 10,000 cents.'
            : 'Settlement completed. Available balance: 2,000 cents.'
        };
      }
    },
    reference: {
      nodes: settlementNodes,
      edges: [
        {id: 'dispatch-settlement', from: 'event', to: 'dispatcher', label: 'Dispatch settlement to subscribers'},
        {id: 'notify-optional', from: 'dispatcher', to: 'optional', label: 'Invoke optional observer'},
        {id: 'report-failure', from: 'optional', to: 'dispatcher', label: 'Catch and record callback error'},
        {id: 'notify-projection', from: 'dispatcher', to: 'projection', label: 'Continue delivery to balance projection'}
      ],
      trace(state, {failOptional}) {
        if (failOptional) state.failures.push('Optional observer failure recorded by dispatcher.');
        state.availableCents = 2000;
        return {
          state,
          frames: [
            {activeNodes: ['event', 'dispatcher'], activeEdges: ['dispatch-settlement'], result: 'The settlement event enters the subscriber dispatcher.'},
            {
              activeNodes: ['dispatcher', 'optional'],
              activeEdges: failOptional ? ['notify-optional', 'report-failure'] : ['notify-optional'],
              result: failOptional ? 'The optional observer throws. The dispatcher records the error and continues.'
                : 'The optional observer handles the event successfully.'
            },
            {activeNodes: ['dispatcher', 'projection'], activeEdges: ['notify-projection'], result: 'The balance projection receives the same event and applies it. Available balance is 2,000 cents.'}
          ],
          result: failOptional
            ? 'Projection completed with 2,000 cents available and the optional observer failure recorded.'
            : 'Settlement and optional observer completed. Available balance: 2,000 cents.'
        };
      }
    }
  }
});

const settlementLessons = [
  {
    id: 'command',
    title: 'Command',
    action: 'Execute and redeliver the same immutable initiation command.',
    initial: {
      state: {type: 'TransferCommand', intentId: 'intent-1', amountCents: 8000, effectCents: 0},
      result: 'Transfer intent-1 for 8,000 cents is ready to execute and replay.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Original command", "Execute intent-1 for 8000", "Command handler"]
            ],
            result: 'The first execution records one 8,000-cent effect under intent-1.'
          },
          {
            moves: [
              ["Redelivered command", "Run using a new intent ID", "Command handler"],
              ["Command handler", "Second effect, total 16000", "Effects"]
            ],
            result: 'Requeuing with another intent identifier applies a second 8,000-cent effect.'
          }
        ],
        state: {effectCents: 16000, originalIntentApplied: true, retryIntentApplied: true}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Immutable intent-1", "Execute original request", "Command handler"],
              ["Command handler", "Record effect under intent-1", "Effects"]
            ],
            result: 'The immutable command keeps intent-1 and records an 8,000-cent effect.'
          },
          {
            moves: [
              ["Redelivered intent-1", "Compare same identity", "Command handler"],
              ["Command handler", "Skip duplicate effect", "Effects", "blocked"]
            ],
            result: 'The original identifier applies one effect and the replay is ignored.'
          }
        ],
        state: {effectCents: 8000, originalIntentApplied: true, replayIgnored: true}
      }
    }
  },
  {
    id: 'command-query-responsibility-segregation',
    title: 'Command Query Responsibility Segregation (CQRS)',
    action: 'Pause the statement projector and request a 5,000-cent reservation after the authoritative debit.',
    initial: {
      state: {type: 'WalletAndStatement', walletAvailableCents: 10000, statementAvailableCents: 10000, requestCents: 5000},
      result: 'The wallet and statement both show 10,000 cents before settlement.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Confirm 8000", "Authoritative debit", "Wallet"],
              ["Wallet", "Projection update still paused", "Statement read model", "blocked"]
            ],
            result: 'Settling P1 for 8,000 cents reduces wallet availability to 2,000 while the paused statement still shows 10,000.'
          },
          {
            moves: [
              ["Statement read model", "Stale 10000 used for decision", "5000-cent reservation"]
            ],
            result: 'The lagging statement still shows enough money and would allow the request.'
          }
        ],
        state: {walletAvailableCents: 2000, statementAvailableCents: 10000, statementWouldAllow: true}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Reserve 5000", "Read authoritative available funds", "Wallet"],
              ["Wallet", "Reject with 2000 available", "Command result"]
            ],
            result: 'The authoritative wallet rejects the 5,000-cent request with 2,000 cents available.'
          },
          {
            moves: [
              ["Settlement event", "Catch up independently", "Statement read model"]
            ],
            result: 'The write model rejects the request. The projection catches up independently.'
          }
        ],
        state: {walletAvailableCents: 2000, statementAvailableCents: 2000, requestRejected: true}
      }
    }
  },
  {
    id: 'commander',
    title: 'Commander',
    action: 'Lose the submission response and resume completion from a checkpoint.',
    initial: {
      state: {type: 'SettlementCommand', paymentId: 'P1', phase: 'Pending', sends: 0},
      result: 'Payment P1 is ready for submission; the response may time out.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Settlement command", "Send before recording progress", "Participant"],
              ["Participant", "Reply lost", "Coordinator", "blocked"]
            ],
            result: 'The participant receives the instruction, but its response times out before a checkpoint is saved.'
          },
          {
            moves: [
              ["Restarted coordinator", "Start again and resend", "Participant"]
            ],
            result: 'Restarting from the beginning sends the instruction a second time.'
          }
        ],
        state: {phase: 'Pending', sends: 2, duplicateSubmission: true}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Coordinator", "Record send checkpoint", "Progress store"],
              ["Coordinator", "Send once", "Participant"]
            ],
            result: 'The coordinator records the send step before reconciliation reports a timeout.'
          },
          {
            moves: [
              ["Progress store", "Resume at pending step", "Resumed coordinator"],
              ["Resumed coordinator", "Look up settled outcome", "Participant"]
            ],
            result: 'The recorded send is reused and reconciliation reaches settled with one send.'
          }
        ],
        state: {phase: 'Settled', sends: 1, checkpointReused: true}
      }
    }
  },
  {
    id: 'data-bus',
    title: 'Data Bus',
    action: 'Send one settlement fact to ledger and export readers and attempt a reader-side mutation.',
    initial: {
      state: {type: 'SettlementNotice', eventId: 'E1', paymentId: 'P1', cents: 8000, readers: ['ledger', 'export']},
      result: 'Settlement E1 for P1 is ready for both readers.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Shared record", "Expose mutable amount", "Ledger reader"],
              ["Shared record", "Same object", "Export reader"]
            ],
            result: 'The mutable shared amount starts at 8,000 cents for the ledger and export readers.'
          },
          {
            moves: [
              ["Export reader", "Change amount to zero", "Shared record"],
              ["Shared record", "Other reader sees mutation", "Ledger reader"]
            ],
            result: 'A mutable shared record allows a reader to change the amount to zero.'
          }
        ],
        state: {sharedAmountCents: 0, readerMutationVisible: true}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Publisher", "Publish immutable E1", "Data bus"]
            ],
            result: 'The bus publishes immutable event E1 and identifies the ledger and export subscribers.'
          },
          {
            moves: [
              ["Data bus", "Deliver unchanged 8000 cents", "Ledger reader"],
              ["Data bus", "Deliver same E1", "Export reader"]
            ],
            result: 'Both readers receive the same 8,000-cent fact.'
          }
        ],
        state: {readerAmountsCents: {ledger: 8000, export: 8000}, sharedFactChanged: false}
      }
    }
  },
  {
    id: 'event-aggregator',
    title: 'Event Aggregator',
    action: 'Open and close the dashboard repeatedly and publish one update.',
    initial: {
      state: {type: 'DashboardSubscriptions', closedPanelSubscriptions: 0, activePanelSubscriptions: 0, handlerCalls: 0},
      result: 'The dashboard can open and close around settlement updates.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Closed panel", "Leave listener attached", "Subscription registry"]
            ],
            result: 'A reopened panel leaves its earlier Change subscription registered.'
          },
          {
            moves: [
              ["Settlement event", "Trigger current and leaked listeners", "Subscription registry"],
              ["Subscription registry", "Invoke three times", "Dashboard"]
            ],
            result: 'Leaked subscriptions invoke the update handler three times.'
          }
        ],
        state: {closedPanelSubscriptions: 2, activePanelSubscriptions: 1, handlerCalls: 3}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Closing panel", "Unsubscribe old listener", "Event aggregator"]
            ],
            result: 'Closing the prior panel disposes its Change subscription before the dashboard reopens.'
          },
          {
            moves: [
              ["Settlement event", "Publish Change", "Event aggregator"],
              ["Event aggregator", "Call current panel once", "Dashboard"]
            ],
            result: 'A closed dashboard unsubscribes and the active dashboard handles the update once.'
          }
        ],
        state: {closedPanelSubscriptions: 0, activePanelSubscriptions: 1, handlerCalls: 1}
      }
    }
  },
  {
    id: 'event-based-asynchronous',
    title: 'Event-Based Asynchronous',
    action: 'Cancel one wait and publish a later settlement to the remaining reader.',
    initial: {
      state: {type: 'SettlementWaits', paymentId: 'P1', availableCents: 10000, heldCents: 0, waitingReaders: 2},
      result: 'Two readers are ready to await settlement for P1.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Payment request", "Place 8000 on hold", "Wallet"]
            ],
            result: 'The wallet reserves 8,000 cents while both readers wait for P1.'
          },
          {
            moves: [
              ["Reader A cancels", "Release underlying payment hold", "Wallet"],
              ["Wallet", "Later confirmation cannot debit", "Settlement handler"]
            ],
            result: 'Interpreting the cancelled wait as payment cancellation releases the hold and prevents later confirmation.'
          }
        ],
        state: {availableCents: 10000, heldCents: 0, firstWait: 'cancelled', secondWait: 'confirmation rejected'}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Reader A cancels", "End only A's wait", "Settlement feed"],
              ["Settlement feed", "Hold remains 8000", "Wallet"]
            ],
            result: 'Cancelling one token ends only that reader\'s wait; the wallet keeps the 8,000-cent hold.'
          },
          {
            moves: [
              ["Later confirmation", "Publish P1 event", "Settlement feed"],
              ["Settlement feed", "Deliver to remaining subscriber", "Reader B"]
            ],
            result: 'Only the wait ends. The hold stays in place and the other reader receives the settlement.'
          }
        ],
        state: {availableCents: 10000, heldCents: 8000, firstWait: 'cancelled', secondWait: 'E1 settled'}
      }
    }
  },
  {
    id: 'event-driven-architecture',
    title: 'Event-Driven Architecture',
    action: 'Confirm settlement while the optional notification handler fails.',
    initial: {
      state: {type: 'SettlementProjection', availableCents: 10000, eventId: 'E1', cents: 8000},
      result: 'Settled event E1 is ready for the statement and notification readers.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Settlement E1", "Call notification first", "Required notice handler"]
            ],
            result: 'The required notification throws IOException while processing settled event E1.'
          },
          {
            moves: [
              ["Required notice handler", "Throws I/O error", "Synchronous workflow"],
              ["Synchronous workflow", "Stops before projection", "Ledger view", "blocked"]
            ],
            result: 'The required synchronous notification prevents the statement update.'
          }
        ],
        state: {availableCents: 10000, notificationError: 'IOException', projectionUpdated: false}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Settlement E1", "Publish fact once", "Topic"],
              ["Topic", "Independent delivery", "Ledger reader"],
              ["Topic", "Independent delivery", "Notice reader"]
            ],
            result: 'The topic delivers E1 independently to the ledger and notification readers.'
          },
          {
            moves: [
              ["Ledger reader", "Update available balance to 2000", "Statement"],
              ["Notice reader", "Failure stays in notice path", "Notification error"]
            ],
            result: 'The statement reaches 2,000 cents despite the notification error.'
          }
        ],
        state: {availableCents: 2000, notificationError: 'IOException', projectionUpdated: true}
      }
    }
  },
  {
    id: 'event-queue',
    title: 'Event Queue',
    action: 'Fill a one-slot queue, restart it and recover from the history.',
    initial: {
      state: {type: 'StatusQueue', capacity: 1, history: ['E1:P1:8000', 'E2:P2:8000'], queued: []},
      result: 'Two settlement events are in history; the process queue has one slot.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Source", "Buffer E1 in single slot", "Volatile queue"],
              ["Source", "Reject E2 while full", "Volatile queue", "blocked"]
            ],
            result: 'The one-slot queue accepts E1 and rejects E2 while full.'
          },
          {
            moves: [
              ["Restart", "Queue loses E1", "Fresh queue"]
            ],
            result: 'Treating the volatile queue as durable loses the queued event on restart.'
          }
        ],
        state: {queued: [], lostEvents: ['E1:P1:8000'], recoveredFromHistory: false}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Source", "Retain source entries", "Replay history"],
              ["Source", "Queue fills and reports full", "Bounded queue"]
            ],
            result: 'The bounded queue reports full instead of hiding the rejected E2 event.'
          },
          {
            moves: [
              ["Replay history", "Re-offer retained events", "Fresh queue"],
              ["Fresh queue", "Resume sequential consumption", "Consumer"]
            ],
            result: 'The bounded queue signals full and durable history supplies the replay.'
          }
        ],
        state: {queued: [], processedEvents: ['E1:P1:8000', 'E2:P2:8000'], recoveredFromHistory: true}
      }
    }
  },
  {
    id: 'event-sourcing',
    title: 'Event Sourcing',
    action: 'Replay the recorded history into an empty settlement projection.',
    initial: {
      state: {type: 'SettlementHistory', availableCents: 10000, events: ['E1:P1:8000', 'E1:P1:8000', 'E2:P2:1000']},
      result: 'The recorded settlement history is ready to rebuild an empty projection.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Event history", "Replay settlement as an instruction", "Transfer sender"]
            ],
            result: 'The history contains duplicate E1 for P1 and a 1,000-cent E2 for P2.'
          },
          {
            moves: [
              ["Transfer sender", "Emits duplicate external P1 calls", "Participant"]
            ],
            result: 'Replaying through the transfer sender makes a second external call for P1.'
          }
        ],
        state: {availableCents: 1000, externalCalls: ['P1', 'P1', 'P2'], duplicateP1Calls: 2}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Event history", "Replay recorded facts", "Ledger projection"],
              ["Ledger projection", "Ignore already applied payment", "Duplicate event"]
            ],
            result: 'The projection applies E1 and E2 from the recorded history, including the duplicate event safely.'
          },
          {
            moves: [
              ["Ledger projection", "Rebuild available balance of 1000", "Statement"]
            ],
            result: 'Projection replay reconstructs 1,000 cents available without issuing a transfer.'
          }
        ],
        state: {availableCents: 1000, externalCalls: [], duplicateP1Calls: 0}
      }
    }
  },
  {
    id: 'mediator',
    title: 'Mediator',
    action: 'Reserve 8,000 cents through the mediator and then attempt another 3,000.',
    initial: {
      state: {type: 'Wallet', availableCents: 10000, reservationCents: 8000, secondReservationCents: 3000},
      result: 'Wallet A has 10,000 cents available before either reservation.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Reserve 8000", "Route to actual wallet", "Mediator"],
              ["Mediator", "First reservation leaves 2000", "Wallet"]
            ],
            result: 'The mediator routes an 8,000-cent reservation to the wallet, leaving 2,000 cents.'
          },
          {
            moves: [
              ["Mediator's separate balance", "Can disagree with wallet", "Second reservation decision"]
            ],
            result: 'A mediator that owns a separate balance can disagree with the wallet.'
          }
        ],
        state: {walletAvailableCents: 2000, mediatorAvailableCents: 7000, balancesAgree: false}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Reserve 8000", "Send typed command", "Mediator"],
              ["Mediator", "Delegate reservation", "Wallet"]
            ],
            result: 'The mediator routes the first reservation to the wallet that owns the balance rules.'
          },
          {
            moves: [
              ["Reserve another 3000", "Route through same mediator", "Wallet"],
              ["Wallet", "Reject based on 2000 available", "Command result"]
            ],
            result: 'The mediator routes to the balance owner and the second reservation is rejected.'
          }
        ],
        state: {walletAvailableCents: 2000, mediatorAvailableCents: 2000, secondReservation: 'InvalidOperationException'}
      }
    }
  },
  {
    id: 'memento',
    title: 'Memento',
    action: 'Restore an edited draft and attempt to apply the same undo idea to a settled payment.',
    initial: {
      state: {type: 'PaymentDraft', recipient: 'B', cents: 8000, localAvailableCents: 10000, externalAvailableCents: 10000},
      result: 'An 8,000-cent draft for recipient B is ready to edit and restore.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Draft", "Save and restore recipient B", "Memento"]
            ],
            result: 'The draft is saved for recipient B, changed to C, and restored to B.'
          },
          {
            moves: [
              ["Local undo", "Restore old balance of 10000", "Local display"],
              ["External settlement", "Still shows 2000", "External statement"]
            ],
            result: 'A local balance undo shows 10,000 cents while the external statement still shows 2,000.'
          }
        ],
        state: {recipient: 'B', localAvailableCents: 10000, externalAvailableCents: 2000}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Draft before submission", "Save recipient B", "Memento"]
            ],
            result: 'The saved memento restores recipient B before submission.'
          },
          {
            moves: [
              ["Memento", "Restore editable recipient B", "Draft"],
              ["Memento", "Cannot reverse settlement", "External ledger", "blocked"]
            ],
            result: 'The draft returns to recipient B and the settled financial state remains authoritative.'
          }
        ],
        state: {recipient: 'B', localAvailableCents: 2000, externalAvailableCents: 2000, draftOnlyRestore: true}
      }
    }
  },
  {
    id: 'microservices-idempotent-consumer',
    title: 'Microservices Idempotent Consumer',
    action: 'Interrupt the consumer around the inbox-and-debit commit and redeliver.',
    initial: {
      state: {type: 'InboxAndDebit', eventId: 'E1', paymentId: 'P1', cents: 8000, inbox: [], debitCents: 0},
      result: 'Settlement event E1 for payment P1 is ready for delivery.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Event E2", "Commit inbox marker alone", "Inbox"],
              ["Consumer interruption", "Debit never commits", "Ledger", "blocked"]
            ],
            result: 'Event E2 is recorded in the inbox before its P2 debit is committed.'
          },
          {
            moves: [
              ["Redelivery E2", "Inbox says already processed", "Consumer"],
              ["Consumer", "Incorrectly skips missing debit", "Ledger", "blocked"]
            ],
            result: 'An inbox marker committed without its effect causes a retry to skip a debit.'
          }
        ],
        state: {inbox: ['E2'], paymentId: 'P2', debitCents: 0, redeliverySkipped: true}
      },
      reference: {
        steps: [
          {
            moves: [
              ["E1 with payment P1", "Mark inbox and debit together", "SQLite transaction"],
              ["SQLite transaction", "Commit durable debit", "Ledger"]
            ],
            result: 'The SQLite consumer commits the E1 inbox marker and P1 debit together.'
          },
          {
            moves: [
              ["Redelivery E1", "Detect existing inbox identity", "Consumer"],
              ["Consumer", "Keep exactly one debit", "Ledger", "blocked"]
            ],
            result: 'The atomic inbox and debit keep one 8,000-cent effect across redelivery.'
          }
        ],
        state: {inbox: ['E1'], paymentId: 'P1', debitCents: 8000, debitCount: 1}
      }
    }
  },
  {
    id: 'microservices-messaging',
    title: 'Microservices Messaging',
    action: 'Decode the same event in two supported envelope versions and change its arrival time.',
    initial: {
      state: {type: 'SettlementEnvelope', eventId: 'E1', paymentId: 'P1', cents: 8000, versions: [1, 2]},
      result: 'Version 1 and version 2 envelopes for E1 are ready to decode.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["v1 and v2 deliveries", "Same event with different timestamps", "Arrival-time key"]
            ],
            result: 'Both supported envelopes describe P1 event E1 for 8,000 cents.'
          },
          {
            moves: [
              ["Arrival-time key", "Classify as two events", "Consumer"]
            ],
            result: 'Arrival-time identity treats the two deliveries as different events.'
          }
        ],
        state: {decodedEventIds: ['E1', 'E1'], arrivalSeconds: [0, 1], identitiesEqual: false}
      },
      reference: {
        steps: [
          {
            moves: [
              ["v1 envelope", "Map id to E1", "Envelope decoder"],
              ["v2 envelope", "Map eventId to E1", "Envelope decoder"]
            ],
            result: 'The v1 id field and v2 eventId field both decode to event E1.'
          },
          {
            moves: [
              ["Envelope decoder", "Resolve both to canonical E1", "Consumer"]
            ],
            result: 'Both envelope versions resolve to the same event identity.'
          }
        ],
        state: {decodedEventIds: ['E1', 'E1'], arrivalSeconds: [0, 1], identitiesEqual: true}
      }
    }
  },
  {
    id: 'poison-pill',
    title: 'Poison Pill',
    action: 'Enqueue two exports, close the worker and try to enqueue a third.',
    initial: {
      state: {type: 'ExportWorker', accepted: [], pending: [], workerOpen: true},
      result: 'Exports P1 and P2 are ready for the worker; P3 will arrive after closure.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Accept P1 and P2", "Insert stop between accepted items", "Worker queue"]
            ],
            result: 'The loose queue contains P1, a stop marker, and already admitted P2.'
          },
          {
            moves: [
              ["Worker queue", "Stop before processing P2", "Worker"],
              ["Worker", "P2 remains behind sentinel", "Pending work", "blocked"]
            ],
            result: 'A sentinel inserted ahead of trailing admitted work leaves an item unprocessed.'
          }
        ],
        state: {accepted: ['P1', 'P2'], processed: ['P1'], pending: ['P2'], p3Accepted: false}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Close admission", "Append sentinel after P1 and P2", "Worker queue"],
              ["Closing worker", "Reject P3", "New submitter"]
            ],
            result: 'Closing the worker rejects P3 after accepting P1 and P2.'
          },
          {
            moves: [
              ["Worker queue", "Drain P1 and P2 before stop", "Worker"]
            ],
            result: 'Closure rejects the third item and both admitted items finish.'
          }
        ],
        state: {accepted: ['P1', 'P2'], processed: ['P1', 'P2'], pending: [], p3Accepted: false}
      }
    }
  },
  {
    id: 'polling-publisher',
    title: 'Polling Pub/Sub',
    action: 'Interrupt polling before the checkpoint, reopen the store and replay.',
    initial: {
      state: {type: 'PollingLedger', cursor: 0, feed: ['P1:8000', 'P2:400', 'P3:50'], debitCents: 0},
      result: 'A durable cursor at zero is ready to poll the three ordered payments.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Apply P1 and P2", "Effects total 8400", "Ledger"],
              ["Cursor writer", "Advance past unprocessed P3", "Checkpoint"]
            ],
            result: 'P1 and P2 account for 8,400 cents; P3 remains unapplied when the process is interrupted.'
          },
          {
            moves: [
              ["Restart reader", "Resume after advanced cursor", "Sequenced feed"],
              ["Sequenced feed", "P3 skipped", "Incomplete result"]
            ],
            result: 'A cursor advanced in advance skips an unapplied payment after restart.'
          }
        ],
        state: {cursor: 3, debitCents: 8400, skippedPayment: 'P3', skippedCents: 50}
      },
      reference: {
        steps: [
          {
            moves: [
              ["P1 applied", "Commit cursor 1 with debit", "Persistent progress"],
              ["Interrupted P2", "Roll back before checkpoint", "Persistent progress"]
            ],
            result: 'The connection closes with cursor 1 after applying P1; P2 remains available to replay.'
          },
          {
            moves: [
              ["Resumed poller", "Read after cursor 1", "Sequenced feed"],
              ["Sequenced feed", "Replay P2 once", "Ledger at 8400"]
            ],
            result: 'The durable cursor and effect move together and replay reaches 8,400 cents once.'
          }
        ],
        state: {cursor: 2, debitCents: 8400, appliedPayments: ['P1', 'P2'], effectCount: 2}
      }
    }
  },
  {
    id: 'publish-subscribe',
    title: 'Publish-Subscribe',
    action: 'Publish one settlement to a receipt reader and an audit reader.',
    initial: {
      state: {type: 'SettlementTopic', eventId: 'E1', paymentId: 'P1', cents: 8000, readers: ['receipt', 'audit']},
      result: 'Settlement event E1 is ready for receipt and audit readers.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Topic", "Offer one event E1", "Shared queue"]
            ],
            result: 'One shared queue contains settlement event E1 for both readers.'
          },
          {
            moves: [
              ["Shared queue", "First reader dequeues E1", "Receipt reader"],
              ["Shared queue", "No copy remains", "Audit reader", "blocked"]
            ],
            result: 'The first reader drains a shared queue and the second cannot receive the event.'
          }
        ],
        state: {receiptEvents: ['E1'], auditEvents: [], remainingSharedEvents: 0}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Subscription topic", "Give receipt subscriber own backlog", "Receipt queue"],
              ["Subscription topic", "Give audit subscriber own backlog", "Audit queue"]
            ],
            result: 'The receipt and audit readers each receive an independent backlog.'
          },
          {
            moves: [
              ["Receipt queue", "Deliver E1", "Receipt reader"],
              ["Audit queue", "Deliver same E1", "Audit reader"]
            ],
            result: 'Both independent queues deliver the same settlement once.'
          }
        ],
        state: {receiptEvents: ['E1'], auditEvents: ['E1'], deliveryCount: 2}
      }
    }
  },
  {
    id: 'saga',
    title: 'Saga',
    action: 'Lose the response after the participant settles and reconcile the same instruction.',
    initial: {
      state: {type: 'WalletSettlement', availableCents: 10000, heldCents: 0, paymentCents: 8000},
      result: 'The wallet has 10,000 cents before reserving payment P1.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Reserve 8000", "Send settlement instruction", "Participant"],
              ["Participant", "Settles but reply is lost", "Wallet", "blocked"]
            ],
            result: 'The wallet reserves 8,000 cents while the participant settles but its response is lost.'
          },
          {
            moves: [
              ["Timeout handler", "Release hold too early", "Wallet"],
              ["Participant", "Later confirmation conflicts", "Wallet"]
            ],
            result: 'Releasing on timeout makes 10,000 cents available and prevents applying later confirmation.'
          }
        ],
        state: {availableCents: 10000, heldCents: 0, debitedCents: 0, confirmation: 'InvalidOperationException'}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Missing response", "Keep outcome unknown", "Saga coordinator"],
              ["Saga coordinator", "Preserve 8000 hold", "Wallet"]
            ],
            result: 'An unknown response leaves the 8,000-cent reservation in place until reconciliation.'
          },
          {
            moves: [
              ["Saga coordinator", "Reconcile the stable instruction", "Participant"],
              ["Participant", "Confirm settlement", "Saga coordinator"],
              ["Saga coordinator", "Apply one debit, 2000 available", "Wallet"]
            ],
            result: 'The reservation survives uncertainty. Confirmation yields 2,000 cents available and one 8,000-cent debit.'
          }
        ],
        state: {availableCents: 2000, heldCents: 0, debitedCents: 8000, confirmation: 'accepted'}
      }
    }
  },
  {
    id: 'state',
    title: 'State',
    action: 'Apply a late pending update after a settled update.',
    initial: {
      state: {type: 'PaymentState', current: 'Pending', arrivals: ['Pending', 'Settled', 'Pending']},
      result: 'Payment P1 is pending before its ordered updates arrive.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Update to Pending then Settled", "Set latest received value", "Mutable display"]
            ],
            result: 'Updates arrive as Pending, Settled, then a late Pending message.'
          },
          {
            moves: [
              ["Late Pending", "Overwrite terminal state", "Mutable display"]
            ],
            result: 'Using arrival order moves the display back to pending.'
          }
        ],
        state: {current: 'Pending', lastArrival: 'Pending', terminalRetained: false}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Pending then Settled", "Accept legal transitions", "PaymentState"]
            ],
            result: 'The state accepts Pending and then the terminal Settled update.'
          },
          {
            moves: [
              ["Late Pending", "Reject transition out of Settled", "PaymentState", "blocked"]
            ],
            result: 'The terminal settled state is retained.'
          }
        ],
        state: {current: 'Settled', lastArrival: 'Pending', terminalRetained: true}
      }
    }
  },
  {
    id: 'transactional-outbox',
    title: 'Transactional Outbox',
    action: 'Commit a payment, then reopen the outbox with a new connection before publication.',
    initial: {
      state: {type: 'AcceptedPayment', paymentId: 'P1', cents: 8000, outbox: []},
      result: 'Payment P1 is ready to be accepted before the relay publishes its event.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Payment writer", "Commit P2 alone", "Payments table"]
            ],
            result: 'P2 is committed to payments before its independent publish write runs.'
          },
          {
            moves: [
              ["Resumed relay", "Scan for P2 event", "Outbox"],
              ["Outbox", "No corresponding event", "Resumed relay"]
            ],
            result: 'Separate writes leave an accepted payment without a recoverable event.'
          }
        ],
        state: {acceptedPayment: 'P2', outbox: [], recoverableEvent: false}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Payment writer", "Insert P1 and hold", "SQLite transaction"],
              ["Payment writer", "Insert P1 message", "SQLite transaction"],
              ["SQLite transaction", "Commit all rows", "Durable database"]
            ],
            result: 'P1 and its outbox event are saved together before the producer stops.'
          },
          {
            moves: [
              ["Resumed relay", "Read committed outbox", "Durable database"],
              ["Durable database", "Return saved P1 event", "Resumed relay"]
            ],
            result: 'The durable outbox retains the payment event for the resumed relay.'
          }
        ],
        state: {acceptedPayment: 'P1', outbox: ['P1'], recoverableEvent: true}
      }
    }
  }
];

export const lessons = {
  observer: {
    experiments: [notificationChannels, settlementFailure]
  },
  ...Object.fromEntries(settlementLessons.map(experiment => [
    experiment.id,
    {experiments: [tracedExperiment(experiment)]}
  ]))
};
