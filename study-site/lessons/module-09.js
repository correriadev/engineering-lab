import {tracedExperiment} from '../simulation.js?v=9';

const entries = [
  {
    id: 'ambassador',
    title: 'Share the attempt budget with the egress proxy',
    action: 'Retry a temporarily unavailable partner through the client and its outbound proxy.',
    initial: {
      state: {type: 'PartnerDelivery', clientRetries: 3, proxyAttemptBudget: 2, deliveries: 0, partnerResponse: 'service unavailable'},
      result: 'Three client retries are ready to reach a partner that returns service unavailable.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Client retries", "Reset transport attempts each time", "Ambassador"]
            ],
            result: 'Each of the three client retries creates a fresh proxy attempt budget of two.'
          },
          {
            moves: [
              ["Ambassador", "Up to six failed deliveries", "Partner"]
            ],
            result: 'A fresh proxy budget on every client retry makes six deliveries.'
          }
        ],
        state: {type: 'DeliveryResult', clientRetries: 3, deliveries: 6, budgetScope: 'per retry', outcome: 'service unavailable'}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Client", "Pass shared two-attempt budget", "Ambassador"]
            ],
            result: 'The client and outbound proxy receive the same two-attempt budget.'
          },
          {
            moves: [
              ["Ambassador", "Forward at most two deliveries", "Partner"],
              ["Ambassador", "Refuse after budget is exhausted", "Next retry", "blocked"]
            ],
            result: 'The shared attempt budget caps the same experiment at two deliveries.'
          }
        ],
        state: {type: 'DeliveryResult', clientRetries: 3, deliveries: 2, budgetScope: 'shared', outcome: 'service unavailable'}
      }
    }
  },
  {
    id: 'caching',
    title: 'Expire cached balances before authorizing a payment',
    action: 'Read a cached balance, debit the account, then decide an 8,000-cent request and expire the cache.',
    initial: {
      state: {type: 'ReceiptCache', account: 'A', ledgerCents: 10000, cachedCents: null, clockTick: 0, cacheTtlTicks: 5, requestCents: 8000},
      result: 'Account A has 10,000 cents before an 8,000-cent debit and the cached read.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Ledger debit", "Update balance to 2000", "Ledger"],
              ["Stored cache entry", "Still shows 10000", "Display cache"]
            ],
            result: 'The cached value remains 10,000 cents after the ledger is debited to 2,000 cents.'
          },
          {
            moves: [
              ["Display cache", "Use stale funds for authorization", "Incorrect approval"]
            ],
            result: 'The stale 10,000-cent value would authorize funds that are no longer available.'
          }
        ],
        state: {type: 'AuthorizationResult', cachedCents: 10000, ledgerCents: 2000, requestCents: 8000, authorized: true, cacheExpired: false}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Authorize 8000", "Check live balance of 2000", "Ledger"],
              ["Ledger", "Refuse reservation", "Decision"]
            ],
            result: 'The authoritative ledger has 2,000 cents and cannot authorize an 8,000-cent request.'
          },
          {
            moves: [
              ["Cache expiry", "Fetch new value from ledger", "Display cache"],
              ["Display cache", "Show 2000", "Reader"]
            ],
            result: 'Authorization uses the authoritative balance and the refreshed read observes 2,000 cents.'
          }
        ],
        state: {type: 'AuthorizationResult', cachedCents: 2000, ledgerCents: 2000, requestCents: 8000, authorized: false, cacheExpired: true}
      }
    }
  },
  {
    id: 'feature-toggle',
    title: 'Pin a payment route while rollout changes',
    action: 'Change rollout from zero to full while P1 is in flight and start P2.',
    initial: {
      state: {type: 'PinnedRollout', rolloutPercent: 0, paymentRoutes: {P1: false}, inFlight: ['P1']},
      result: 'Payment P1 is in flight on the original route while rollout is at zero percent.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Start P1 at zero percent", "Select old route", "Initial router decision"]
            ],
            result: 'Changing rollout to 100 percent makes a fresh route calculation select the new cohort for P1.'
          },
          {
            moves: [
              ["Rollout changes to 100 percent", "Recalculate P1 and switch route", "P1 retry"]
            ],
            result: 'Recomputing the route switches P1 to the new cohort mid-operation.'
          }
        ],
        state: {type: 'RolloutResult', rolloutPercent: 100, paymentRoutes: {P1: true, P2: true}, p1RouteChanged: true}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Start P1 at zero percent", "Pin original assignment", "Assignment store"]
            ],
            result: 'P1 retains its zero-percent route assignment for the whole operation.'
          },
          {
            moves: [
              ["Assignment store", "Keep existing route", "P1 retry"],
              ["New rollout", "Route new P2 to new implementation", "P2 initiation"]
            ],
            result: 'P1 keeps its original route and P2 uses the new one.'
          }
        ],
        state: {type: 'RolloutResult', rolloutPercent: 100, paymentRoutes: {P1: false, P2: true}, p1RouteChanged: false}
      }
    }
  },
  {
    id: 'health-check',
    title: 'Separate API liveness from broker delivery readiness',
    action: 'Disable the broker while the API can still persist accepted work.',
    initial: {
      state: {type: 'OutboxHealth', alive: true, databaseWritable: true, brokerReachable: false, acceptedWork: 0},
      result: 'The API can persist accepted work while the broker is unavailable.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Broker outage", "Delivery readiness is false", "Combined health probe"]
            ],
            result: 'The broker outage makes delivery readiness false while the database remains writable.'
          },
          {
            moves: [
              ["Combined health probe", "Treat broker failure as dead API", "Unneeded restart"]
            ],
            result: 'Treating delivery readiness as liveness restarts a healthy API.'
          }
        ],
        state: {type: 'HealthResult', alive: true, readyToAccept: true, readyToDeliver: false, restartRequested: true}
      },
      reference: {
        steps: [
          {
            moves: [
              ["API and writable DB", "Report live and ready to accept", "Acceptance probe"]
            ],
            result: 'The API process is alive and its writable database lets it accept work.'
          },
          {
            moves: [
              ["Unavailable broker", "Report delivery unavailable only", "Delivery probe"],
              ["Acceptance probe", "Continue to accept and persist", "Outbox writer"]
            ],
            result: 'The API stays alive and ready to accept, while delivery readiness is false.'
          }
        ],
        state: {type: 'HealthResult', alive: true, readyToAccept: true, readyToDeliver: false, restartRequested: false}
      }
    }
  },
  {
    id: 'leader-election',
    title: 'Fence writes from an expired leader',
    action: 'Transfer leadership after lease expiry and let the old leader try to write.',
    initial: {
      state: {type: 'Coordinator', leaseOwner: 'old', leaseToken: 1, leaseExpiresAtTick: 5, clockTick: 4, cursor: 0},
      result: 'The old leader holds a lease until tick 5 and the cursor is ready for a fenced write.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["New leader", "Advance cursor to 42", "Unfenced store"]
            ],
            result: 'The new leader takes over at tick 5 and advances the cursor to 42.'
          },
          {
            moves: [
              ["Former leader", "Overwrite cursor with 4", "Unfenced store"]
            ],
            result: 'The old writer overwrites the cursor with 4.'
          }
        ],
        state: {type: 'LeadershipResult', leaseOwner: 'new', cursor: 4, staleWriteAccepted: true}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Old lease expires", "Grant new leader a newer token", "Election coordinator"]
            ],
            result: 'At tick 5 the new leader receives a fresh lease token after the old lease expires.'
          },
          {
            moves: [
              ["New leader", "Write 42 with current token", "Fenced store"],
              ["Former leader", "Reject stale token", "Fenced store", "blocked"]
            ],
            result: 'The current lease writes cursor 42 and storage rejects the stale token.'
          }
        ],
        state: {type: 'LeadershipResult', leaseOwner: 'new', currentToken: 2, cursor: 42, staleWriteAccepted: false}
      }
    }
  },
  {
    id: 'microservices-api-gateway',
    title: 'Preserve request identity through the gateway',
    action: 'Forward and retry the same initiation request through the gateway.',
    initial: {
      state: {type: 'InitiationRequest', method: 'POST', path: '/instant-payments', query: '?lang=en', body: {payer: 'A', receiver: 'B', amountCents: 8000}, idempotencyKey: 'p1', correlationId: 'c1'},
      result: 'The initiation request has a body, query, client identity, correlation id, and idempotency key.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Client request", "Rebuild HTTP request", "API gateway"]
            ],
            result: 'The gateway forwards the request body and query to the payments route.'
          },
          {
            moves: [
              ["API gateway", "Send retry with regenerated identity", "Payment handler"]
            ],
            result: 'Rebuilding the request changes the idempotency key.'
          }
        ],
        state: {type: 'GatewayResult', route: '/payments', query: '?lang=en', bodyPreserved: true, idempotencyKey: 'new-key', identityPreserved: false}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Client request", "Receive payment initiation request", "API gateway"]
            ],
            result: 'The gateway forwards the original body, JSON content type, client id, and query.'
          },
          {
            moves: [
              ["API gateway", "Route to payments and preserve key and correlation", "Payment handler"]
            ],
            result: 'The gateway retains the request body, query, correlation and idempotency key.'
          }
        ],
        state: {type: 'GatewayResult', route: '/payments', query: '?lang=en', bodyPreserved: true, clientId: 'payer', correlationId: 'c1', idempotencyKey: 'p1', identityPreserved: true}
      }
    }
  },
  {
    id: 'microservices-distributed-tracing',
    title: 'Link each broker delivery to its publication trace',
    action: 'Consume the same published event twice.',
    initial: {
      state: {type: 'PublishedEvent', traceId: 'trace-p1', publicationSpan: 'publish-p1', deliveryCount: 0},
      result: 'One published event is ready for two broker deliveries.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Publication span", "Context dropped in transit", "Delivery metadata"]
            ],
            result: 'The retry consumer starts a new trace without the publication parent.'
          },
          {
            moves: [
              ["Consumer retry", "Start unrelated trace", "Orphan span"]
            ],
            result: 'An orphan consumer has an unrelated trace and cannot be tied to publication.'
          }
        ],
        state: {type: 'TraceResult', deliveries: 2, traceIdsLinkedToPublication: 1, orphanConsumer: true}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Publication span", "Forward trace ID and parent span", "First delivery span"]
            ],
            result: 'The first delivery uses the publication trace and parent span.'
          },
          {
            moves: [
              ["Publication span", "Same parent, new consumer span ID", "Retry delivery span"]
            ],
            result: 'Both deliveries share the publication trace and parent but use distinct consumer spans.'
          }
        ],
        state: {type: 'TraceResult', deliveries: 2, sharedTrace: true, sharedParent: true, distinctConsumerSpans: true, orphanConsumer: false}
      }
    }
  },
  {
    id: 'microservices-log-aggregation',
    title: 'Filter interleaved logs by payment identity',
    action: 'Correlate interleaved log entries with identical timestamps.',
    initial: {
      state: {type: 'ServiceLog[]', entries: [{payment: 'p2', service: 'worker', sequence: 2, tick: 7}, {payment: 'p1', service: 'worker', sequence: 2, tick: 7}, {payment: 'p1', service: 'api', sequence: 1, tick: 7}]},
      result: 'Three API and worker log entries from two payments share tick 7.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["API P1 and worker P1", "Both at tick 7", "Aggregated log"],
              ["Worker P2", "Also at tick 7", "Aggregated log"]
            ],
            result: 'All three entries have tick 7, including an unrelated worker entry for p2.'
          },
          {
            moves: [
              ["Aggregated log", "Group by time and mix both payments", "Mixed timeline"]
            ],
            result: 'Grouping only by tick mixes three entries from different payments.'
          }
        ],
        state: {type: 'LogResult', groupingKey: 'tick', tick: 7, entriesMixed: 3, unrelatedPayments: ['p2']}
      },
      reference: {
        steps: [
          {
            moves: [
              ["API P1", "Record with payment correlation", "Aggregated log"],
              ["Worker P1", "Record with same correlation", "Aggregated log"]
            ],
            result: 'Filtering by p1 selects its API and worker entries despite the shared tick.'
          },
          {
            moves: [
              ["Aggregated log", "Filter by P1 and order events", "Payment P1 timeline"]
            ],
            result: 'Filtering by P1 reconstructs the API and worker timeline.'
          }
        ],
        state: {type: 'LogResult', groupingKey: 'payment', payment: 'p1', services: ['api', 'worker'], unrelatedPayments: []}
      }
    }
  },
  {
    id: 'microservices-self-registration',
    title: 'Expire worker registrations that stop renewing',
    action: "Advance the clock until worker A's registration expires.",
    initial: {
      state: {type: 'WorkerDirectory', workers: {a: {heartbeatTick: 4}, b: {heartbeatTick: 5}}, leaseTicks: 5, clockTick: 5},
      result: 'Worker A last renewed at tick 4 while worker B renewed at tick 5.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Workers A and B", "Register once", "Permanent registry"]
            ],
            result: 'Worker B renews at tick 10 while worker A has sent no heartbeat.'
          },
          {
            moves: [
              ["Permanent registry", "Still advertise expired worker A", "Discovery"]
            ],
            result: 'A directory without expiry keeps routing to A.'
          }
        ],
        state: {type: 'RegistrationResult', clockTick: 10, eligibleWorkers: ['a', 'b'], expiredWorkersRemoved: false}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Worker B", "Renew presence lease", "Worker directory"]
            ],
            result: 'Worker B renews its registration at tick 10.'
          },
          {
            moves: [
              ["Worker directory", "Exclude expired A, return B", "Discovery"]
            ],
            result: 'Only worker B remains eligible.'
          }
        ],
        state: {type: 'RegistrationResult', clockTick: 5, eligibleWorkers: ['b'], expiredWorkersRemoved: true}
      }
    }
  },
  {
    id: 'registry',
    title: 'Reject duplicate and unknown adapter keys',
    action: 'Register the same adapter key twice and then look up a missing key.',
    initial: {
      state: {type: 'Adapters', registrations: {psp: 'a'}, attemptedDuplicate: 'b', missingKey: 'typo'},
      result: 'Adapter psp is registered as a before a duplicate and unknown lookup are attempted.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Register adapter A", "Set key psp", "Mutable dictionary"]
            ],
            result: 'Registering psp as b overwrites the existing adapter a.'
          },
          {
            moves: [
              ["Register adapter B", "Overwrite psp silently", "Mutable dictionary"]
            ],
            result: 'Last-write-wins silently selects the second adapter.'
          }
        ],
        state: {type: 'RegistryResult', psp: 'b', duplicateError: false, missingKey: 'typo', unknownKeyError: false}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Register adapter A", "Add psp once", "Registry"],
              ["Register adapter B", "Reject duplicate psp", "Registry"]
            ],
            result: 'The registry reports a duplicate-key error when b is registered under psp.'
          },
          {
            moves: [
              ["Resolve psp", "Return original A", "Registry"],
              ["Resolve unknown key", "Report missing registration", "Registry"]
            ],
            result: 'Duplicate and unknown keys report errors, and the original adapter remains registered.'
          }
        ],
        state: {type: 'RegistryResult', psp: 'a', duplicateError: true, missingKey: 'typo', unknownKeyError: true}
      }
    }
  },
  {
    id: 'sharding',
    title: 'Place equal-value payments by account across partitions',
    action: 'Partition the same twenty equal-value payments.',
    initial: {
      state: {type: 'PartitionedStatements', accounts: 20, paymentCents: 8000, partitionCount: 4, totalCents: 0},
      result: 'Twenty accounts are ready to write equal 8,000-cent payments into four partitions.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Twenty payments at 8000", "Route by same amount key", "Amount partitioner"]
            ],
            result: 'All twenty payments have the same 8,000-cent amount.'
          },
          {
            moves: [
              ["Amount partitioner", "All rows in one shard", "Hot shard"]
            ],
            result: 'An amount-based key concentrates the payments in one partition.'
          }
        ],
        state: {type: 'ShardingResult', partitionKey: 'amount', partitionCount: 4, occupiedPartitions: 1, paymentCount: 20, totalCents: 160000}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Twenty distinct accounts", "Route by account identity", "Account partitioner"]
            ],
            result: 'The fixture writes one 8,000-cent payment for each of twenty distinct accounts.'
          },
          {
            moves: [
              ["Account partitioner", "Spread across four shards", "Statement partitions"],
              ["Statement partitions", "Preserve total 160000", "Close result"]
            ],
            result: 'Account-based placement uses the four-partition fixture and preserves the total of 160,000 cents.'
          }
        ],
        state: {type: 'ShardingResult', partitionKey: 'account', partitionCount: 4, occupiedPartitions: 4, paymentCount: 20, totalCents: 160000}
      }
    }
  },
  {
    id: 'strangler',
    title: 'Shadow reads without replaying source writes',
    action: 'Shadow a receipt read during migration and compare disagreeing projections.',
    initial: {
      state: {type: 'StranglerReads', authoritativeBalanceCents: 2000, projectedBalanceCents: 1800, sourceWrites: 0},
      result: 'The authoritative receipt balance is 2,000 cents and the shadow projection reports 1,800 cents.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Migration comparison", "Read legacy 2000 and shadow 1800", "Divergent results"]
            ],
            result: 'The source returns 2,000 cents while the shadow projection disagrees at 1,800 cents.'
          },
          {
            moves: [
              ["Dual-write handler", "Apply debit repeatedly", "Legacy balance at 1800"]
            ],
            result: 'Duplicating writes moves the source balance twice, to 1,800 cents.'
          }
        ],
        state: {type: 'MigrationResult', sourceBalanceCents: 1800, projectionBalanceCents: 1800, sourceWrites: 2, mismatchRecorded: false}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Migration router", "Read authoritative 2000", "Legacy system"],
              ["Migration router", "Shadow-read 1800", "Replacement"]
            ],
            result: 'The router returns the authoritative 2,000-cent read and records disagreement with 1,800 cents.'
          },
          {
            moves: [
              ["Migration router", "Record disagreement and serve 2000", "Caller"],
              ["Migration router", "No financial write from shadow read", "Authoritative ledger", "blocked"]
            ],
            result: 'The authoritative read still returns 2,000 cents and records the mismatch.'
          }
        ],
        state: {type: 'MigrationResult', sourceBalanceCents: 2000, projectionBalanceCents: 1800, sourceWrites: 0, mismatchRecorded: true}
      }
    }
  }
];

export const lessons = Object.fromEntries(entries.map(experiment => [
  experiment.id, {experiments: [tracedExperiment(experiment)]}
]));
