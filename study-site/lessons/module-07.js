import {tracedExperiment} from '../simulation.js?v=9';

const entries = [
  {
    id: 'backpressure',
    title: "Fill the import queue",
    action: 'Fill a one-slot channel and pause the consumer.',
    initial: {
      state: {type: 'ReceiptChannel', capacity: 1, queuedRows: [], consumer: 'paused', workloadRows: 1000},
      result: 'A one-slot channel is empty while its consumer is paused and 1,000 rows are ready.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Importer", "Continues submitting during pause", "Unbounded backlog"]
            ],
            result: 'The unbounded importer accepts rows while the consumer is paused.'
          },
          {
            moves: [
              ["Unbounded backlog", "Grows to 1000 rows", "Pending work"]
            ],
            result: 'The unchecked importer accumulates the entire 1,000-row workload.'
          }
        ],
        state: {type: 'ImportResult', acceptedRows: 1000, queuedRows: 1000, producer: 'unblocked'}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Importer", "Fill slot with first row", "One-slot backlog"],
              ["Importer", "Suspend next write until capacity returns", "One-slot backlog", "blocked"]
            ],
            result: 'The bounded channel accepts one row and the next write waits at capacity.'
          },
          {
            moves: [
              ["Consumer", "Dequeue and free capacity", "One-slot backlog"],
              ["One-slot backlog", "Wake blocked writer", "Importer"]
            ],
            result: 'The next producer waits and resumes when the consumer frees a slot.'
          }
        ],
        state: {type: 'ImportResult', capacity: 1, nextWrite: 'resumed after read', producer: 'backpressured'}
      }
    }
  },
  {
    id: 'circuit-breaker',
    title: "Retry during the cooldown",
    action: 'Fail a partner lookup, retry before the cooldown, then advance five ticks and probe.',
    initial: {
      state: {type: 'PartnerCircuit', clockTick: 0, cooldownTicks: 5, partner: 'available for lookup'},
      result: 'The partner circuit is closed at tick 0 and ready for a lookup.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Lookup", "First request fails", "Partner"]
            ],
            result: 'The first lookup fails and the partner remains unavailable.'
          },
          {
            moves: [
              ["Retry", "Call failing partner again", "Partner"]
            ],
            result: 'Repeated calls reach the failing partner during cooldown.'
          }
        ],
        state: {type: 'CircuitResult', clockTick: 0, cooldownTicksRemaining: 5, partnerCallsDuringCooldown: 2, outcome: 'failure repeated'}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Closed circuit", "Forward first lookup", "Partner"],
              ["Partner", "Failure opens circuit", "Open circuit"],
              ["Open circuit", "Suppress repeat during cooldown", "Partner", "blocked"]
            ],
            result: 'The failed lookup opens the circuit and suppresses a repeat during cooldown.'
          },
          {
            moves: [
              ["Clock reaches tick 5", "Permit one recovery attempt", "Probe"]
            ],
            result: 'At tick 5 the circuit permits a recovery probe.'
          },
          {
            moves: [
              ["Probe", "Perform recovery lookup", "Partner"],
              ["Partner", "Success closes circuit", "Closed circuit"]
            ],
            result: 'The open circuit suppresses the repeat and a successful probe restores service.'
          }
        ],
        state: {type: 'CircuitResult', clockTick: 5, suppressedRepeats: 1, probe: 'settled', circuit: 'closed'}
      }
    }
  },
  {
    id: 'fallback',
    title: "Read the last known status",
    action: 'Make the participant unavailable after a pending observation.',
    initial: {
      state: {type: 'PaymentObservation', status: 'pending', tick: 4, source: 'partner'},
      result: 'Payment P1 was observed as pending at tick 4 from the partner.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Status request", "Lookup fails", "Partner"]
            ],
            result: 'The participant is unavailable when the next observation is requested.'
          },
          {
            moves: [
              ["Default response", "Invent settled", "Caller"]
            ],
            result: 'A default response changes the payment to settled.'
          }
        ],
        state: {type: 'FallbackResult', status: 'settled', tick: 9, source: 'default'}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Status request", "Lookup fails", "Partner"],
              ["Partner failure", "Choose fallback path", "Cached observation"]
            ],
            result: 'The participant is unavailable and the last observation is retained.'
          },
          {
            moves: [
              ["Cached observation", "Pending at tick 4, source cache", "Caller"]
            ],
            result: 'The cached pending status is shown with its original time and source.'
          }
        ],
        state: {type: 'FallbackResult', status: 'pending', tick: 4, source: 'cache'}
      }
    }
  },
  {
    id: 'fanout-fanin',
    title: "Combine incomplete lookup results",
    action: 'Complete source A but make source B unavailable in the same closing.',
    initial: {
      state: {type: 'ClosingSources', sources: {A: 'pending', B: 'pending'}, subtotalCents: 0},
      result: 'Sources A and B are ready to contribute to the same closing.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Source A", "Return subtotal 8000", "Unchecked join"]
            ],
            result: 'Source A completes with a subtotal of 8,000 cents.'
          },
          {
            moves: [
              ["Unchecked join", "Report total as complete", "Closing summary"]
            ],
            result: 'The partial subtotal is presented as a complete closing.'
          }
        ],
        state: {type: 'ClosingResult', subtotalCents: 8000, missingSources: [], presentedAs: 'complete'}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Closing request", "Query independently", "Source A"],
              ["Closing request", "Query independently", "Source B"]
            ],
            result: 'Source A completes while source B fails in the same closing.'
          },
          {
            moves: [
              ["Source A", "Contribute subtotal 8000", "Result join"],
              ["Source B", "Mark missing source", "Result join"],
              ["Result join", "Partial result, missing B", "Closing summary"]
            ],
            result: 'The result displays the 8,000-cent subtotal and identifies source B as missing.'
          }
        ],
        state: {type: 'ClosingResult', subtotalCents: 8000, missingSources: ['B'], presentedAs: 'partial'}
      }
    }
  },
  {
    id: 'microservices-bulkhead',
    title: "Saturate the receipt exporter",
    action: 'Hold five exports during the same burst of eight payment queries and then drain.',
    initial: {
      state: {type: 'CapacityFixture', exports: 5, paymentQueries: 8, exportsHeld: true, fixture: 'simulated in-memory workload'},
      result: 'Five exports are held while eight payment queries are ready in a synthetic in-memory workload.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Slow exports", "Occupy both shared workers", "Shared pool"],
              ["Payment reads", "Wait in the same backlog", "Shared pool"]
            ],
            result: 'Two shared workers run exports while the six-slot queue fills during the query burst.'
          },
          {
            moves: [
              ["Shared pool", "No free worker for payment reads", "Payment result", "blocked"]
            ],
            result: 'Shared capacity completes no payment queries during congestion and shows backlog and rejections.'
          }
        ],
        state: {
          type: 'CapacityResult', resourceLayout: 'shared', runningExports: 2, queueSlots: 6,
          completedPaymentQueriesDuringCongestion: 0, paymentBacklog: 6, rejectedPaymentQueries: 5,
          fixture: 'simulated in-memory workload', timing: 'not measured'
        }
      },
      reference: {
        steps: [
          {
            moves: [
              ["Slow export", "Occupies only export worker", "Export pool"],
              ["Payment reads", "Use independent slot", "Payment pool"],
              ["Payment pool", "Complete a query during outage", "Payment result"]
            ],
            result: 'An isolated payment worker completes a query while an export remains held.'
          },
          {
            moves: [
              ["Export gate releases", "Drain admitted export work", "Export pool"],
              ["Payment pool", "Complete admitted payment work", "Payment result"]
            ],
            result: 'Isolated capacity lets at least one payment query finish while exports are held. Admitted work completes after release.'
          }
        ],
        state: {
          type: 'CapacityResult', resourceLayout: 'isolated', runningExportsDuringCongestion: 1,
          completedPaymentQueriesDuringCongestion: 1, completedExportsAfterDrain: 5,
          completedPaymentQueriesAfterDrain: 8, fixture: 'simulated in-memory workload', timing: 'not measured'
        }
      }
    }
  },
  {
    id: 'microservices-load-shedding',
    title: "Reject excess export work",
    action: 'Saturate the optional export lane and submit another job.',
    initial: {
      state: {type: 'OptionalExportLane', capacity: 1, acceptedJobs: [1], queuedJobs: [1]},
      result: 'The one-slot optional export lane has accepted job 1 and is full.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["New job 2", "Displace accepted job 1", "Full optional lane"]
            ],
            result: 'Submitting job 2 replaces the oldest item in the full lane.'
          },
          {
            moves: [
              ["Full optional lane", "Loses acknowledged work", "Dropped job 1"]
            ],
            result: 'Dropping the oldest task discards work that was accepted.'
          }
        ],
        state: {type: 'LoadShedResult', acceptedJobs: [2], lostAcceptedJobs: [1], rejectedJobs: []}
      },
      reference: {
        steps: [
          {
            moves: [
              ["New job 2", "Reject before acknowledging", "Full optional lane", "blocked"]
            ],
            result: 'The full lane rejects job 2 at admission and keeps accepted job 1.'
          },
          {
            moves: [
              ["Full optional lane", "Deliver already admitted job 1", "Consumer"]
            ],
            result: 'Excess work is rejected at admission and the accepted item completes.'
          }
        ],
        state: {type: 'LoadShedResult', acceptedJobs: [1], rejectedJobs: [2], completedJobs: [1]}
      }
    }
  },
  {
    id: 'queue-based-load-leveling',
    title: "Replay an interrupted receipt queue",
    action: 'Queue two receipts, process one and restart the consumer.',
    initial: {
      state: {type: 'ReceiptQueue', receiptIds: ['R1', 'R2'], acknowledged: [], consumer: 'running'},
      result: 'Receipts R1 and R2 are queued before the consumer processes one.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Receipt jobs R1 and R2", "Buffer in volatile queue", "In-memory backlog"],
              ["In-memory backlog", "Process first receipt", "Worker"]
            ],
            result: 'The consumer processes R1 from an in-memory queue.'
          },
          {
            moves: [
              ["Restart", "Drop pending R2", "Empty backlog"]
            ],
            result: 'The volatile queue loses the waiting receipt.'
          }
        ],
        state: {type: 'QueueRestartResult', processed: ['R1'], pending: [], lost: ['R2'], storage: 'volatile'}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Receipt jobs R1 and R2", "Persist before processing", "File spool"],
              ["Worker", "Acknowledge R1", "File spool"]
            ],
            result: 'The consumer acknowledges R1 after processing it.'
          },
          {
            moves: [
              ["File spool", "Reopen and find pending R2", "Restarted worker"]
            ],
            result: 'Reopening the spool preserves the second receipt.'
          }
        ],
        state: {type: 'QueueRestartResult', processed: ['R1'], pending: ['R2'], lost: [], storage: 'durable spool'}
      }
    }
  },
  {
    id: 'rate-limiting-pattern',
    title: "Share a request window",
    action: 'Call clients A and B inside the same window and advance to its boundary.',
    initial: {
      state: {type: 'ClientWindows', budget: 1, windowTicks: 10, clockTick: 0, clients: ['A', 'B']},
      result: 'Clients A and B are ready to call inside a ten-tick window.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Client A", "Consume one shared permit", "Global window"]
            ],
            result: 'Client A consumes the single permit at tick 0.'
          },
          {
            moves: [
              ["Client B", "Denied after A used permit", "Global window", "blocked"]
            ],
            result: 'A is able to consume the window shared with B.'
          }
        ],
        state: {type: 'RateLimitResult', clientAAtTick0: 'allowed', clientBAtTick9: 'rejected', scope: 'global'}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Client A", "Use independent permit", "Window A"],
              ["Client B", "Use independent permit", "Window B"]
            ],
            result: 'Client A and client B each use their own permit inside the window.'
          },
          {
            moves: [
              ["Window A", "Renew on next boundary", "Client A"],
              ["Window B", "Separate budget retained", "Client B"]
            ],
            result: 'Client B has its own budget and client A becomes eligible again at tick 10.'
          }
        ],
        state: {type: 'RateLimitResult', clientAAtTick0: 'allowed', clientBAtTick9: 'allowed', clientAAtTick10: 'allowed', scope: 'per client'}
      }
    }
  },
  {
    id: 'retry',
    title: "Retry an uncertain operation",
    action: 'Retry a lookup after commit and inject cancellation into a later in-flight attempt.',
    initial: {
      state: {type: 'PaymentLookup', paymentId: 'P1', commitState: 'not committed', cancellation: 'not requested'},
      result: 'Lookup P1 is ready to commit before its response is observed.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["First attempt with new ID", "Commit before response loss", "Partner"]
            ],
            result: 'The first lookup commits with a new identity, then its response is lost.'
          },
          {
            moves: [
              ["Retry with different new ID", "Commit second distinct effect", "Partner"]
            ],
            result: 'A new identity on every attempt creates two logical effects.'
          }
        ],
        state: {type: 'RetryResult', attempts: 2, identities: ['attempt-1', 'attempt-2'], logicalEffects: 2, laterCancellationAttempts: 0}
      },
      reference: {
        steps: [
          {
            moves: [
              ["P1 first attempt and retry", "Reuse the same identity", "Partner"],
              ["Partner", "Return one logical effect", "Client"]
            ],
            result: 'Two lookup attempts retain identity P1 and produce one logical effect.'
          },
          {
            moves: [
              ["Cancel later lookup", "Abort active attempt", "Retry policy"],
              ["Retry policy", "Do not start another attempt", "Partner", "blocked"]
            ],
            result: 'Two attempts retain one identity, and a cancellation prevents another attempt.'
          }
        ],
        state: {type: 'RetryResult', attempts: 2, identity: 'P1', logicalEffects: 1, laterAttemptsBeforeCancellation: 1, laterAttemptsAfterCancellation: 0}
      }
    }
  },
  {
    id: 'throttling',
    title: "Pace exports around a payment lookup",
    action: 'Queue two exports and perform a payment query between processing ticks.',
    initial: {
      state: {type: 'ExportQueue', jobs: ['e1', 'e2'], paymentQuery: 'waiting', tick: 0},
      result: 'Exports e1 and e2 are queued and a payment query is ready.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Export batch", "Release e1 and e2 together", "Worker"]
            ],
            result: 'The worker starts both exports without a pacing boundary.'
          },
          {
            moves: [
              ["Worker", "Payment query waits until both complete", "Interactive result"]
            ],
            result: 'Running exports without pacing delays the payment query until both finish.'
          }
        ],
        state: {type: 'ThrottleResult', order: ['e1', 'e2', 'payment-query'], paymentQueryPosition: 2, pacing: 'none'}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Tick 1", "Release e1", "Export pacer"],
              ["Export pacer", "Process one export", "Worker"]
            ],
            result: 'One tick processes export e1.'
          },
          {
            moves: [
              ["Payment input", "Run the payment query between ticks", "Interactive result"],
              ["Tick 2", "Release only e2", "Export pacer"]
            ],
            result: 'One export runs before the payment query and one runs afterward.'
          }
        ],
        state: {type: 'ThrottleResult', order: ['e1', 'payment-query', 'e2'], paymentQueryPosition: 1, pacing: 'one export per tick'}
      }
    }
  }
];

export const lessons = Object.fromEntries(entries.map(experiment => [
  experiment.id, {experiments: [tracedExperiment(experiment)]}
]));
