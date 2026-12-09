import {tracedExperiment} from '../simulation.js?v=9';

// These synthetic traces describe the fixed fixtures in CompositionTests only.
const entries = [
  {
    id: 'arrange-act-assert',
    title: 'Reach the duplicate-payment assertion',
    action: 'Arrange a funded account and send the same payment intent twice.',
    initial: {
      state: {type: 'PaymentIntentFixture', account: 'A', openingBalanceCents: 10000, amountCents: 8000, idempotencyKey: 'p1', requests: 2},
      result: 'Synthetic fixture: account A holds 10,000 cents before two requests with key p1.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Funded fixture", "First request reserves 8000", "Service under test"]
            ],
            result: 'The first request reserves 8,000 cents; a network error stops the second request before duplicate handling.'
          },
          {
            moves: [
              ["Unrelated network fault", "Blocks second request before duplicate path", "Service under test", "blocked"],
              ["Test result", "Reports I/O failure instead", "Duplicate assertion"]
            ],
            result: 'An unrelated network fault stops the second request first, masking the duplicate-handling defect.'
          }
        ],
        state: {type: 'TestObservation', account: 'A', balanceCents: 2000, duplicatePathReached: false, maskingFailure: 'network'}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Seeded account", "Arrange 10000 available and fixed key P1", "Test fixture"]
            ],
            result: 'Both requests reach the service with the same p1 key and 8,000-cent amount.'
          },
          {
            moves: [
              ["Test fixture", "Act twice with same intent", "PaymentService"],
              ["PaymentService", "Assert one effect and 2000 available", "Test assertion"]
            ],
            result: 'The test exercises the duplicate path itself and observes 2,000 cents available after one effect.'
          }
        ],
        state: {type: 'TestObservation', account: 'A', balanceCents: 2000, duplicatePathReached: true, effects: 1}
      }
    }
  },
  {
    id: 'clean-architecture',
    title: 'Keep the reservation rule in the domain',
    action: 'Apply the same reservation with and without a healthy transport.',
    initial: {
      state: {type: 'BalanceFixture', account: 'A', openingBalanceCents: 10000, reservationCents: 8000, transportAmountHeader: null},
      result: 'Synthetic fixture: account A has 10,000 cents and the transport has no amount header.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Missing amount header", "Transport parsing fails", "Coupled reservation rule"]
            ],
            result: 'The rule reads the amount from the HTTP request before calling Balance.Reserve.'
          },
          {
            moves: [
              ["Coupled reservation rule", "Domain operation never receives amount", "Balance", "blocked"]
            ],
            result: 'Coupling the rule to transport fields prevents the reservation from being evaluated independently.'
          }
        ],
        state: {type: 'ReservationResult', account: 'A', availableCents: 10000, transportRequired: true, reservationApplied: false}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Use case", "Pass 8000 cents directly", "Domain Balance"]
            ],
            result: 'The domain method receives only the 8,000-cent amount.'
          },
          {
            moves: [
              ["Domain Balance", "Return 2000 available without HTTP", "Reservation outcome"]
            ],
            result: 'The domain evaluates the amount and preserves the 2,000-cent outcome without a transport dependency.'
          }
        ],
        state: {type: 'ReservationResult', account: 'A', availableCents: 2000, transportRequired: false, reservationApplied: true}
      }
    }
  },
  {
    id: 'delegation',
    title: 'Delegate payment key normalization to one type',
    action: 'Normalize equivalent instant payment keys from two entry points.',
    initial: {
      state: {type: 'InstantPaymentKeyFixture', inputs: [' PAY@EXAMPLE ', 'Pay@Example'], entryPoints: ['HTTP', 'worker']},
      result: 'Two equivalent payment keys enter the HTTP and worker paths.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["HTTP input", "Normalize with local trim and case rules", "HTTP adapter"]
            ],
            result: 'The HTTP adapter trims and lowercases PAY@EXAMPLE.'
          },
          {
            moves: [
              ["Worker input", "Use different normalization", "Worker adapter"],
              ["Worker adapter", "Different key result", "Divergent identities"]
            ],
            result: 'Copied adapters normalize the keys differently.'
          }
        ],
        state: {type: 'NormalizationResult', httpKey: 'pay@example', workerKey: 'PAY@EXAMPLE', keysMatch: false}
      },
      reference: {
        steps: [
          {
            moves: [
              ["HTTP key", "Delegate normalization", "InstantPaymentKey"],
              ["Worker key", "Delegate normalization", "InstantPaymentKey"]
            ],
            result: 'Both entry points delegate their input to the InstantPaymentKey type.'
          },
          {
            moves: [
              ["InstantPaymentKey", "Return one canonical identity", "Both callers"]
            ],
            result: 'Both entry points produce the same normalized key value.'
          }
        ],
        state: {type: 'NormalizationResult', normalizedKey: 'pay@example', keysMatch: true}
      }
    }
  },
  {
    id: 'dependency-injection',
    title: 'Inject replayable reservation dependencies',
    action: 'Use a deterministic clock and fixture repository to reserve 8,000 cents.',
    initial: {
      state: {type: 'ReserveFundsFixture', account: 'A', openingBalanceCents: 10000, reservationCents: 8000, clockTick: 7},
      result: 'Synthetic fixture: account A has 10,000 cents and the replay clock is fixed at tick 7.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["ReserveFunds", "Construct empty store and wall clock internally", "Hidden dependencies"]
            ],
            result: 'The service constructs an empty repository and a wall-clock function internally.'
          },
          {
            moves: [
              ["Empty account store", "Fixture account unavailable", "Reservation failure"]
            ],
            result: 'Constructing the dependencies internally fails to find the fixture account.'
          }
        ],
        state: {type: 'ReservationResult', account: 'A', availableCents: null, tick: null, fixtureFound: false}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Composition", "Supply seeded accounts and tick-7 clock", "ReserveFunds"]
            ],
            result: 'The service receives the seeded repository and deterministic clock.'
          },
          {
            moves: [
              ["ReserveFunds", "Reserve 8000 against test account", "Wallet"],
              ["Wallet", "Return 2000 available at tick 7", "Result"]
            ],
            result: 'The injected dependencies yield 2,000 cents available at tick 7.'
          }
        ],
        state: {type: 'ReservationResult', account: 'A', availableCents: 2000, tick: 7, fixtureFound: true}
      }
    }
  },
  {
    id: 'execute-around',
    title: 'Release a statement resource around parsing',
    action: 'Throw a format error while processing a statement resource.',
    initial: {
      state: {type: 'StatementResourceFixture', input: 'broken', format: 'integer', resourceOpen: true},
      result: 'Synthetic fixture: an open statement resource is ready to parse the invalid value broken.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Manual scope", "Acquire reader and invoke parser", "Statement parser"]
            ],
            result: 'Parsing broken throws FormatException before the manual cleanup statement.'
          },
          {
            moves: [
              ["Statement parser", "Throw before cleanup", "Caller"],
              ["Caller", "Skip disposal statement", "Open reader", "blocked"]
            ],
            result: 'Manual cleanup after the parsing step is skipped.'
          }
        ],
        state: {type: 'ResourceResult', error: 'FormatException', resourceReleased: false, cleanupReached: false}
      },
      reference: {
        steps: [
          {
            moves: [
              ["ResourceScope", "Acquire owned reader", "Statement parser"]
            ],
            result: 'The scope acquires the statement resource before parsing broken.'
          },
          {
            moves: [
              ["Statement parser", "Throw format error", "ResourceScope"],
              ["ResourceScope", "Release reader in cleanup", "Resource"],
              ["ResourceScope", "Re-throw format error", "Caller"]
            ],
            result: 'The resource is released and the format error still propagates.'
          }
        ],
        state: {type: 'ResourceResult', error: 'FormatException', resourceReleased: true, cleanupReached: true}
      }
    }
  },
  {
    id: 'hexagonal-architecture',
    title: 'Use one settlement contract across adapters',
    action: 'Read one settlement through the in-memory port and the HTTP adapter.',
    initial: {
      state: {type: 'SettlementFixture', paymentId: 'p', memoryStatus: 'settled', httpJson: {status: 'settled', newField: true}},
      result: 'Synthetic fixture: payment p is settled in memory and the HTTP payload includes a new field.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Partner response", "Include status and newField", "Literal JSON consumer"]
            ],
            result: 'The HTTP adapter returns settled with an additional newField property.'
          },
          {
            moves: [
              ["Literal JSON consumer", "Exact format comparison fails", "Broken lookup"]
            ],
            result: 'A literal partner-JSON dependency breaks when the payload shape changes.'
          }
        ],
        state: {type: 'SettlementResult', paymentId: 'p', status: null, payloadAccepted: false, adapterCoupledToJson: true}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Memory adapter", "Return settled via status port", "Application core"]
            ],
            result: 'The in-memory adapter returns settled through the application port.'
          },
          {
            moves: [
              ["HTTP adapter", "Decode partner response to port result", "Application core"]
            ],
            result: 'Both adapters return settled through the application port.'
          }
        ],
        state: {type: 'SettlementResult', paymentId: 'p', status: 'settled', payloadAccepted: true, adapterCoupledToJson: false}
      }
    }
  },
  {
    id: 'layered-architecture',
    title: 'Render balances through a read-only service',
    action: 'Render the balance twice through the same page flow.',
    initial: {
      state: {type: 'ReceiptPageFixture', account: 'A', openingBalanceCents: 10000, displayCount: 0},
      result: 'Synthetic fixture: the receipt page starts with account A at 10,000 cents.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Receipt rendering", "Reach directly into mutable accounts", "Account table"]
            ],
            result: 'The rendering path writes directly to the account table while displaying the balance.'
          },
          {
            moves: [
              ["Account table", "Hidden reservation changes 10000 to 9900", "Receipt page"]
            ],
            result: 'The rendering path writes directly to the table and changes the visible balance to 9,900 cents.'
          }
        ],
        state: {type: 'DisplayResult', visibleBalanceCents: 9900, sourceBalanceCents: 9900, sourceMutated: true}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Receipt page", "Request read-only available amount", "Statement layer"]
            ],
            result: 'The page reads account A through the StatementLayer.'
          },
          {
            moves: [
              ["Statement layer", "Read 10000 without mutation", "Account owner"],
              ["Statement layer", "Return 10000 to display", "Receipt page"]
            ],
            result: 'A read-only service renders 10,000 cents without mutating the source.'
          }
        ],
        state: {type: 'DisplayResult', visibleBalanceCents: 10000, sourceBalanceCents: 10000, sourceMutated: false}
      }
    }
  },
  {
    id: 'marker-interface',
    title: 'Deduplicate marked message effects',
    action: 'Redeliver a marked message for the same payment.',
    initial: {
      state: {type: 'DeliveryFixture', paymentId: 'p1', marked: true, deliveries: 2, effectsApplied: 0},
      result: 'Synthetic fixture: the same marked payment message is delivered twice.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["First marked confirmation", "Marker check only", "Consumer"]
            ],
            result: 'The marker makes each delivery eligible without checking whether its effect ran.'
          },
          {
            moves: [
              ["Repeated marked confirmation", "Same marker still passes", "Consumer"],
              ["Consumer", "Apply second effect", "Ledger"]
            ],
            result: 'The marker alone applies the effect twice.'
          }
        ],
        state: {type: 'DeliveryResult', paymentId: 'p1', deliveries: 2, effectsApplied: 2, identityChecked: false}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Marked confirmation", "Record payment identity with first effect", "Consumer ledger"]
            ],
            result: 'The consumer records the payment identity when the first delivery applies its effect.'
          },
          {
            moves: [
              ["Redelivery", "Already-applied identity blocks another effect", "Consumer ledger", "blocked"]
            ],
            result: "The consumer's identity check applies one effect."
          }
        ],
        state: {type: 'DeliveryResult', paymentId: 'p1', deliveries: 2, effectsApplied: 1, identityChecked: true}
      }
    }
  },
  {
    id: 'monolithic-architecture',
    title: 'Keep shared balances behind their owner',
    action: 'Run initiation and display in the same host, then attempt another reservation.',
    initial: {
      state: {type: 'MonolithFixture', account: 'A', openingBalanceCents: 10000, paymentCents: 8000, sharedHost: true},
      result: 'Synthetic fixture: initiation and receipt display share account A with 10,000 cents.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Display module", "Write shared table without owner", "Copied accounts table"]
            ],
            result: 'The display module bypasses the reservation owner and subtracts 8,000 cents from a copied shared table.'
          },
          {
            moves: [
              ["Copied accounts table", "Balance falls to minus 6000", "Display"]
            ],
            result: 'Sharing writable tables directly can produce a negative balance.'
          }
        ],
        state: {type: 'BalanceResult', account: 'A', availableCents: -6000, ownerEnforced: false}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Initiation module", "Call reservation within same host", "Account owner"]
            ],
            result: 'The initiation module reserves 8,000 cents through the authoritative account owner.'
          },
          {
            moves: [
              ["Display module", "Read through same account owner", "Account owner"],
              ["Account owner", "2000 remains, refuse overspend", "Modules"]
            ],
            result: 'Modules call the authoritative owner, which reports 2,000 cents and rejects overspending.'
          }
        ],
        state: {type: 'BalanceResult', account: 'A', availableCents: 2000, ownerEnforced: true, overspendRejected: true}
      }
    }
  },
  {
    id: 'monostate',
    title: 'Keep participant configuration per instance',
    action: 'Configure two participants independently in the same process.',
    initial: {
      state: {type: 'ParticipantFixture', participants: ['first', 'second'], addresses: ['A', 'B']},
      result: 'Synthetic fixture: the first participant uses address A and the second uses address B.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["First instance", "Assign A to class-wide field", "Shared static address"]
            ],
            result: 'The first object writes address A to shared static configuration.'
          },
          {
            moves: [
              ["Second instance", "Assign B to same field", "Shared static address"],
              ["Shared static address", "First instance now sees B", "First instance"]
            ],
            result: 'Setting the second participant also changes the first instance\'s address.'
          }
        ],
        state: {type: 'ParticipantResult', firstAddress: 'B', secondAddress: 'B', configurationShared: true}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Participant A", "Store A in its own options", "Options A"]
            ],
            result: 'The first object keeps its own address A.'
          },
          {
            moves: [
              ["Participant B", "Store B independently", "Options B"],
              ["Options A", "First address still A", "Participant A"]
            ],
            result: 'Each participant keeps its own address.'
          }
        ],
        state: {type: 'ParticipantResult', firstAddress: 'A', secondAddress: 'B', configurationShared: false}
      }
    }
  },
  {
    id: 'multiton',
    title: 'Expire cached partner clients',
    action: 'Read the same client\'s instance across expiry and introduce additional participant IDs.',
    initial: {
      state: {type: 'PartnerClientsFixture', participantId: 'a', firstLookupTick: 0, expiryTick: 5, capacity: 5, additionalParticipantCount: 44},
      result: 'Synthetic fixture: client a is cached until tick 5 and the registry capacity is five.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["New participant keys", "Create cached instance for every key", "Permanent registry"]
            ],
            result: 'The registry stores each of the 44 additional participant IDs without expiry.'
          },
          {
            moves: [
              ["Permanent registry", "Retain all 44 entries", "Live clients"]
            ],
            result: 'An eternal registry retains all 44 entries in the fixture.'
          }
        ],
        state: {type: 'ClientRegistryResult', liveEntries: 44, expiryEnabled: false, reusedAtExpiry: false}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Lookup A at tick 4", "Reuse keyed client", "Expiring registry"]
            ],
            result: 'The lookup at tick 4 reuses client a and the tick 5 lookup renews the expired entry.'
          },
          {
            moves: [
              ["Lookup A at tick 5", "Replace expired A and evict old keys", "Expiring registry"],
              ["Expiring registry", "Five live entries retained", "Live clients"]
            ],
            result: 'The reusable entry is renewed at expiry and the live registry stays at five entries.'
          }
        ],
        state: {type: 'ClientRegistryResult', liveEntries: 5, expiryEnabled: true, reusedAtExpiry: true}
      }
    }
  },
  {
    id: 'mute-idiom',
    title: 'Handle optional failures and propagate financial failures',
    action: 'Fail an optional notification and a financial persistence operation.',
    initial: {
      state: {type: 'CommitFixture', optionalDelivery: 'offline', financialPersistence: 'offline'},
      result: 'Synthetic fixture: both the optional notification and financial persistence operation fail offline.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Required persistence", "Throws IOException", "Broad mute wrapper"]
            ],
            result: 'The commit wrapper catches the financial IOException and continues.'
          },
          {
            moves: [
              ["Broad mute wrapper", "Report committed anyway", "False success"]
            ],
            result: 'Swallowing the persistence exception falsely reports a successful commit.'
          }
        ],
        state: {type: 'CommitResult', optionalFailureHandled: true, financialErrorPropagated: false, committed: true}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Optional delivery", "Handle expected failure locally", "Notification result"],
              ["Notification result", "Return false", "Caller"]
            ],
            result: 'The optional notification failure is handled locally and Send returns false.'
          },
          {
            moves: [
              ["Required persistence", "Propagate financial failure", "Caller"]
            ],
            result: 'The optional failure is handled locally and the financial error propagates.'
          }
        ],
        state: {type: 'CommitResult', optionalFailureHandled: true, financialErrorPropagated: true, committed: false}
      }
    }
  },
  {
    id: 'object-mother',
    title: 'Create independent payment fixtures',
    action: 'Create two fixture payments and reserve funds in the first fixture.',
    initial: {
      state: {type: 'PaymentFixturePair', accounts: {first: 10000, second: 10000}, statuses: {first: 'reconciling', second: 'reconciling'}, reservationCents: 8000},
      result: 'Synthetic fixture: two pending payments start with separate 10,000-cent accounts.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Fixture factory", "Return same mutable account twice", "Shared account"]
            ],
            result: 'Both scenarios receive the same mutable account instance.'
          },
          {
            moves: [
              ["First test payment", "Reserve 8000", "Shared account"],
              ["Shared account", "Second fixture now sees 2000", "Second fixture"]
            ],
            result: 'Sharing a mutable account makes the second scenario observe 2,000 cents.'
          }
        ],
        state: {type: 'FixtureResult', secondAccountCents: 2000, sharedMutableAccount: true}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Object Mother", "Create fresh pending fixture", "First account"],
              ["Object Mother", "Create separate pending fixture", "Second account"]
            ],
            result: 'Each scenario receives a fresh payment fixture and account.'
          },
          {
            moves: [
              ["Reserve in first fixture", "First balance becomes 2000", "First account"],
              ["Second account", "Independent balance remains 10000", "Second fixture"]
            ],
            result: 'Independent fixtures leave the second account at 10,000 cents.'
          }
        ],
        state: {type: 'FixtureResult', secondAccountCents: 10000, sharedMutableAccount: false}
      }
    }
  },
  {
    id: 'onion-architecture',
    title: 'Keep persistence types outside the reservation core',
    action: 'Run the reservation after replacing the outer repository with a test double.',
    initial: {
      state: {type: 'ReservationPortFixture', account: 'A', openingBalanceCents: 10000, reservationCents: 8000, port: 'IBalances'},
      result: 'Synthetic fixture: account A has 10,000 cents behind the IBalances domain contract.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Inner use case", "Requires infrastructure DataRow", "Outer store"]
            ],
            result: 'The inner reservation contract requires a persistence-specific DataRow type.'
          },
          {
            moves: [
              ["Test adapter", "Domain Balance cannot satisfy DataRow contract", "Inner use case", "blocked"]
            ],
            result: 'The inner contract requires a persistence-specific type.'
          }
        ],
        state: {type: 'ReservationResult', account: 'A', availableCents: 10000, portSubstitutable: false, persistenceTypeRequired: true}
      },
      reference: {
        steps: [
          {
            moves: [
              ["In-memory adapter", "Implement domain account port", "Core account contract"]
            ],
            result: 'The in-memory adapter implements the domain contract and returns a Balance.'
          },
          {
            moves: [
              ["Reservation core", "Reserve against domain Balance", "Core account contract"],
              ["Core account contract", "Return 2000 remaining", "Application result"]
            ],
            result: 'The core accepts the domain contract and leaves 2,000 cents in the fixture.'
          }
        ],
        state: {type: 'ReservationResult', account: 'A', availableCents: 2000, portSubstitutable: true, persistenceTypeRequired: false}
      }
    }
  },
  {
    id: 'resource-acquisition-is-initialization',
    title: 'Dispose a reader when cancellation propagates',
    action: 'Cancel a statement stream while holding its reader resource.',
    initial: {
      state: {type: 'StatementStreamFixture', readerOpen: true, cancellationRequested: true},
      result: 'Synthetic fixture: a statement reader is open when stream cancellation is requested.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Cancellation", "Interrupt statement read", "Manual resource owner"]
            ],
            result: 'Cancellation throws before the manual reader cleanup statement.'
          },
          {
            moves: [
              ["Manual resource owner", "Exit before release", "Open stream", "blocked"]
            ],
            result: 'The abandoned reader remains open.'
          }
        ],
        state: {type: 'StreamResult', error: 'OperationCanceledException', readerReleased: false, cancellationPropagated: true}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Acquire stream", "Scope owns disposable resource", "Await-using scope"]
            ],
            result: 'The scope owns the reader while the statement stream observes cancellation.'
          },
          {
            moves: [
              ["Cancellation", "Unwind scoped read", "Await-using scope"],
              ["Await-using scope", "Dispose resource and propagate cancellation", "Caller"]
            ],
            result: 'Scoped disposal releases the reader while cancellation propagates.'
          }
        ],
        state: {type: 'StreamResult', error: 'OperationCanceledException', readerReleased: true, cancellationPropagated: true}
      }
    }
  },
  {
    id: 'servant',
    title: 'Mask receipt identifiers without changing balances',
    action: 'Render two receipt identifiers through a shared formatter.',
    initial: {
      state: {type: 'ReceiptFixture', identifiers: ['123456', '654321'], accountBalanceCents: 8000},
      result: 'Synthetic fixture: outgoing and refund receipts share a formatter while account A holds 8,000 cents.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Format identifier", "Helper reserves one cent", "Wallet"]
            ],
            result: 'The ownerless formatting helper reserves one cent while rendering a receipt.'
          },
          {
            moves: [
              ["Wallet", "Available balance changes to 7999", "Statement reader"]
            ],
            result: 'An ownerless helper mutates the account while formatting.'
          }
        ],
        state: {type: 'ReceiptResult', maskedIdentifiers: ['***456'], accountBalanceCents: 7999, accountMutated: true}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Outgoing 123456", "Mask through shared receipt interface", "ReceiptPrivacy"],
              ["Refund 654321", "Mask through same servant", "ReceiptPrivacy"]
            ],
            result: 'The shared servant masks outgoing 123456 and refund 654321.'
          },
          {
            moves: [
              ["ReceiptPrivacy", "Return ***456 and ***321", "Display"],
              ["ReceiptPrivacy", "No money operation", "Wallet", "blocked"]
            ],
            result: 'Both identifiers are masked without changing the balance.'
          }
        ],
        state: {type: 'ReceiptResult', maskedIdentifiers: ['***456', '***321'], accountBalanceCents: 8000, accountMutated: false}
      }
    }
  },
  {
    id: 'service-layer',
    title: 'Keep initiation writes out of balance queries',
    action: 'Reuse an initiation key with a changed amount, then read the account.',
    initial: {
      state: {type: 'InitiationFixture', account: 'A', openingBalanceCents: 10000, idempotencyKey: 'k', firstAmountCents: 8000, changedAmountCents: 50},
      result: 'Synthetic fixture: key k first reserves 8,000 cents from account A, then is retried with 50 cents.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Initiate with key k", "Reserve 8000 and reject changed intent", "Payment service"]
            ],
            result: 'The first initiation reserves funds and the changed-payload retry is rejected.'
          },
          {
            moves: [
              ["Unchecked balance query", "Reserve another 50 while reading", "Wallet"],
              ["Wallet", "Return 1950 after hidden write", "Caller"]
            ],
            result: 'Putting transactional work in a query changes the balance to 1,950 cents.'
          }
        ],
        state: {type: 'InitiationResult', account: 'A', availableCents: 1950, changedPayloadRejected: true, queryMutatedBalance: true}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Changed amount under key k", "Compare with existing intent", "Initiation service"],
              ["Initiation service", "Reject changed payload", "Caller"]
            ],
            result: 'The changed amount under key k is rejected as a different immutable intent.'
          },
          {
            moves: [
              ["Balance lookup", "Read through query operation", "Statement layer"],
              ["Statement layer", "Return 2000 without write", "Caller"]
            ],
            result: 'The initiation rejects the changed payload and the query returns 2,000 cents without a debit.'
          }
        ],
        state: {type: 'InitiationResult', account: 'A', availableCents: 2000, changedPayloadRejected: true, queryMutatedBalance: false}
      }
    }
  },
  {
    id: 'service-locator',
    title: 'Supply dependencies during composition',
    action: 'Resolve a balance service before and after configuring the dependency.',
    initial: {
      state: {type: 'LocatorFixture', registration: null, account: 'A', openingBalanceCents: 10000, reservationCents: 8000},
      result: 'Synthetic fixture: the locator has no balance registration and account A holds 10,000 cents.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Runtime service request", "Resolve IBalances before registration", "Service locator"]
            ],
            result: 'A balance service is requested before any registration is configured.'
          },
          {
            moves: [
              ["Service locator", "Missing dependency fails at resolution", "Caller"]
            ],
            result: 'The missing registration is discovered at runtime during lookup.'
          }
        ],
        state: {type: 'CompositionResult', registrationPresent: false, resolutionSucceeded: false, availableCents: null}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Composition", "Register seeded IBalances", "Service locator"],
              ["Service locator", "Resolve configured account store", "Composition"]
            ],
            result: 'Composition registers the seeded balance store and resolves it through IBalances.'
          },
          {
            moves: [
              ["Composition", "Supply resolved store to service", "ReserveFunds"],
              ["ReserveFunds", "Return 2000 after reservation", "Caller"]
            ],
            result: 'Constructor composition supplies the dependency and the fixture returns 2,000 cents.'
          }
        ],
        state: {type: 'CompositionResult', registrationPresent: true, resolutionSucceeded: true, availableCents: 2000}
      }
    }
  },
  {
    id: 'singleton',
    title: 'Keep singleton state immutable',
    action: 'Restart a host after recording a processed payment identity.',
    initial: {
      state: {type: 'HostFixture', paymentId: 'p', statusCode: 1, decodedStatus: 'rejected', processedInMemory: true},
      result: 'Synthetic fixture: host history records payment p while immutable status code 1 means rejected.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Payment p", "Remember only in running process", "Local deduplication set"]
            ],
            result: 'The first host stores payment p in process-local duplicate history.'
          },
          {
            moves: [
              ["Host restart", "New empty set accepts p again", "Replacement process"]
            ],
            result: 'An in-memory singleton loses its history and admits the payment again.'
          }
        ],
        state: {type: 'RestartResult', paymentAdmittedAgain: true, statusCatalogValue: 'rejected', mutableHistoryShared: false}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Callers", "Access one shared instance", "StatusCatalog singleton"]
            ],
            result: 'The singleton exposes the immutable codebook entry for status code 1.'
          },
          {
            moves: [
              ["StatusCatalog singleton", "Decode code 1 as rejected", "Caller"],
              ["Restarted host", "Same immutable code mapping", "Caller"]
            ],
            result: 'The singleton is used for immutable status codes, which remain stable independently of host history.'
          }
        ],
        state: {type: 'RestartResult', paymentAdmittedAgain: false, statusCatalogValue: 'rejected', mutableHistoryShared: false}
      }
    }
  },
  {
    id: 'subclass-sandbox',
    title: 'Limit simulated partner operations',
    action: 'Simulate a participant response at and above the acceptance limit.',
    initial: {
      state: {type: 'ParticipantFixture', acceptanceLimitCents: 8000, requestedCents: [8000, 8001], pspBalanceCents: 10000},
      result: 'Synthetic fixture: a participant accepts 8,000 cents, rejects 8,001 cents, and the PSP holds 10,000 cents.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Subclass behavior", "Take direct wallet reference", "PSP ledger"]
            ],
            result: 'An unrestricted subclass receives direct access to the PSP balance.'
          },
          {
            moves: [
              ["Subclass behavior", "Reserve 8000 in external owner's ledger", "PSP ledger"]
            ],
            result: 'Unrestricted subclass behavior writes directly to the PSP ledger.'
          }
        ],
        state: {type: 'ParticipantResult', responses: ['settled'], pspBalanceCents: 2000, ledgerAccessLimited: false}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Payment amounts 8000 and 8001", "Invoke threshold variant through base hook", "Sandboxed behavior"]
            ],
            result: 'The threshold behavior handles 8,000 cents as settled and 8,001 cents as rejected.'
          },
          {
            moves: [
              ["Sandboxed behavior", "Emit settled or rejected", "Outcome history"],
              ["Sandboxed behavior", "No direct PSP ledger access", "PSP ledger", "blocked"]
            ],
            result: 'Limited operations return settled and rejected responses while the PSP balance stays intact.'
          }
        ],
        state: {type: 'ParticipantResult', responses: ['settled', 'rejected'], pspBalanceCents: 10000, ledgerAccessLimited: true}
      }
    }
  },
  {
    id: 'trampoline',
    title: 'Traverse long reference chains with a trampoline',
    action: 'Traverse the long reference chain and then add a cycle.',
    initial: {
      state: {type: 'ReferenceChainFixture', links: 20000, terminalPosition: 20000, callStackBudget: 128, cycleAdded: false},
      result: 'Synthetic fixture: 20,000 reference links lead to terminal position 20,000.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Start at reference 0", "Nest a call for each link", "Recursive traversal"]
            ],
            result: 'The bounded recursive demonstration follows only 128 positions.'
          },
          {
            moves: [
              ["Recursive traversal", "Depth budget stops at 128", "Incomplete traversal"]
            ],
            result: 'A bounded demonstration of direct recursion stops without reaching the end.'
          }
        ],
        state: {type: 'TraversalResult', visitedPositions: 128, reachedTerminal: false, cycleDetected: false}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Start at reference 0", "Return next-step thunk to loop", "Trampoline"],
              ["Trampoline", "Iterate 20001 positions on one execution stack", "Result"]
            ],
            result: 'The trampoline visits all 20,001 positions on the valid reference chain.'
          },
          {
            moves: [
              ["Repeated reference", "Detect existing visit", "Trampoline"],
              ["Trampoline", "Reject cycle", "Caller"]
            ],
            result: 'The traversal visits 20,001 positions on the valid chain and detects the cycle.'
          }
        ],
        state: {type: 'TraversalResult', visitedPositions: 20001, reachedTerminal: true, cycleDetected: true}
      }
    }
  },
  {
    id: 'twin',
    title: 'Share receipt status between reader and exporter',
    action: 'Change a receipt\'s status after creating the two complementary capabilities.',
    initial: {
      state: {type: 'ReceiptStatusFixture', paymentId: 'p', currentStatus: 'accepted', readerAndExporterShareSource: true},
      result: 'Synthetic fixture: reader and exporter are created while payment p is accepted.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Exporter", "Read independently captured Accepted value", "Disconnected reader"]
            ],
            result: 'The disconnected exporter captures a separate source that always reports accepted.'
          },
          {
            moves: [
              ["Status source changes to Settled", "Disconnected reader retains old value", "Exporter", "blocked"]
            ],
            result: 'The disconnected export still reads accepted.'
          }
        ],
        state: {type: 'ExportResult', paymentId: 'p', exportedStatus: 'accepted', sourceShared: false}
      },
      reference: {
        steps: [
          {
            moves: [
              ["View and exporter", "Use same receipt reader", "Shared reader"]
            ],
            result: 'The reader is created over the current receipt-status source.'
          },
          {
            moves: [
              ["Status source changes to Settled", "Read current status", "Shared reader"],
              ["Shared reader", "Export p,settled", "Exporter"]
            ],
            result: 'The export sees the shared updated status settled.'
          }
        ],
        state: {type: 'ExportResult', paymentId: 'p', exportedStatus: 'settled', sourceShared: true}
      }
    }
  }
];

export const lessons = Object.fromEntries(entries.map(experiment => [
  experiment.id, {experiments: [tracedExperiment(experiment)]}
]));
