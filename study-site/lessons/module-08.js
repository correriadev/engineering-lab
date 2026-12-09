import {tracedExperiment} from '../simulation.js?v=9';

const entries = [
  {
    id: 'acyclic-visitor',
    title: "Add a refund-only audit",
    action: 'Add a refund-only audit to the same mixed movement list.',
    initial: {
      state: {type: 'Movement[]', rows: ['Credit(1, 8000)', 'Credit(2, 8000)', 'Refund(3, 2000)', 'Credit(1, 8000)'], audit: 'RefundAudit'},
      result: 'The mixed fixture contains credits and one refund for the optional refund audit.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Refund audit", "Provides refund behavior only", "Mandatory visitor contract"]
            ],
            result: 'A mandatory visitor requires credit handling that RefundAudit does not implement.'
          },
          {
            moves: [
              ["Mandatory visitor contract", "Also requires credit method", "Refund audit", "blocked"]
            ],
            result: 'A mandatory visitor containing a credit operation cannot use the refund-only visitor.'
          }
        ],
        state: {type: 'AuditResult', visitor: 'mandatory', creditAccepted: false, refundsAudited: 0}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Credit", "No credit audit capability", "Refund audit", "blocked"]
            ],
            result: 'The credit is skipped because RefundAudit only implements IAudit<Refund>.'
          },
          {
            moves: [
              ["Refund ID 3", "Invoke optional refund interface", "Refund audit"],
              ["Refund audit", "Record ID 3", "Audit result"]
            ],
            result: 'The optional audit handles the supported refund and skips the unsupported credit.'
          }
        ],
        state: {type: 'AuditResult', visitor: 'optional', auditedRefundIds: [3], creditAccepted: false}
      }
    }
  },
  {
    id: 'collection-pipeline',
    title: "Total the payment and return rows",
    action: 'Aggregate two same-amount payments and an offsetting return.',
    initial: {
      state: {type: 'Movement[]', rows: ['Credit(1, 8000)', 'Credit(2, 8000)', 'Refund(3, 2000)', 'Credit(1, 8000)']},
      result: 'The fixture has two independent 8,000-cent credits, a 2,000-cent refund, and one redelivery.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Credits A and B", "Both have amount 8000", "Amount-based deduplication"]
            ],
            result: 'Deduplicating the two 8,000-cent credits by amount drops one independent payment.'
          },
          {
            moves: [
              ["Amount-based deduplication", "Drop an independent payment", "Net total 6000"]
            ],
            result: 'Deduplicating by amount drops a valid payment and reports 6,000 cents.'
          }
        ],
        state: {type: 'CollectionResult', deduplicationKey: 'amount', closingCents: 6000, droppedPaymentId: 2}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Credits A and B", "Retain different movement IDs", "Collection pipeline"]
            ],
            result: 'The account pipeline groups the original rows by movement identity.'
          },
          {
            moves: [
              ["Collection pipeline", "Deduplicate IDs, apply refund, sum", "Net total 14000"]
            ],
            result: 'Grouping by identity preserves both payments and totals 14,000 cents.'
          }
        ],
        state: {type: 'CollectionResult', deduplicationKey: 'movement identity', closingCents: 14000, paymentIds: [1, 2], refundId: 3}
      }
    }
  },
  {
    id: 'composite',
    title: "Total the reconciliation tree",
    action: 'Add a reconciliation sub-batch to a report that already contains it.',
    initial: {
      state: {type: 'Batch', leaf: 'Credit(1, 8000)', repeatedLeaf: true, refund: 'Refund(3, 2000)'},
      result: 'The report contains the same credit sub-batch twice and one 2,000-cent refund.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Report", "Traverse the same shared leaf from both parents", "Nested batches"]
            ],
            result: 'The report traverses the shared leaf batch once through each parent.'
          },
          {
            moves: [
              ["Nested batches", "Count credit twice and refund once", "Incorrect total 14000"]
            ],
            result: 'Traversing the duplicate sub-batch reports 14,000 cents.'
          }
        ],
        state: {type: 'CompositeResult', traversedLeafCopies: 2, creditIds: [1, 1], refundId: 3, closingCents: 14000}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Report", "Traverse leaf and child batches uniformly", "Composite tree"]
            ],
            result: 'The aggregate applies its movement identity rule across nested batches.'
          },
          {
            moves: [
              ["Composite tree", "Count each movement ID once", "Net total 6000"]
            ],
            result: "The aggregate's identity rule counts eligible movements once and closes at 6,000 cents."
          }
        ],
        state: {type: 'CompositeResult', distinctCreditIds: [1], refundId: 3, closingCents: 6000}
      }
    }
  },
  {
    id: 'data-locality',
    title: "Scan the same statement data",
    action: 'Sum the same known dataset through contiguous and linked representations.',
    initial: {
      state: {type: 'LocalityFixture', firstAmount: 1, lastAmount: 100000, recordCount: 100000, representation: 'array and linked chain'},
      result: 'Both locality representations are built from amounts 1 through 100,000.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Known sequence", "Drop final amount 100000 cents", "Truncated array"]
            ],
            result: 'The truncated array omits the final fixture amount of 100,000 cents.'
          },
          {
            moves: [
              ["Truncated array", "Sum different input", "Invalid comparison"]
            ],
            result: 'Omitting the final record produces a different sum and invalidates comparison.'
          }
        ],
        state: {type: 'LocalityResult', representation: 'truncated array', recordsConsumed: 99999, sumCents: 4999950000}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Same 100000 amounts", "Lay out next to each other", "Contiguous scan"],
              ["Same 100000 amounts", "Follow linked nodes", "Linked scan"]
            ],
            result: 'The contiguous scan consumes all 100,000 fixture amounts.'
          },
          {
            moves: [
              ["Contiguous scan", "Total 5000050000", "Compare equal totals"],
              ["Linked scan", "Same total", "Compare equal totals"]
            ],
            result: 'Both layouts consume identical inputs and return 5,000,050,000 cents.'
          }
        ],
        state: {type: 'LocalityResult', representations: ['array', 'linked chain'], recordsConsumed: 100000, sumCents: 5000050000, sumsMatch: true}
      }
    }
  },
  {
    id: 'dirty-flag',
    title: "Refresh the total after a refund",
    action: 'Read a statement total, then apply a 2,000-cent refund.',
    initial: {
      state: {type: 'StatementFixture', creditCents: 8000, refundCents: 2000, materializedTotalCents: null},
      result: 'The statement starts with an 8,000-cent credit before its total is read.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Initial credit", "Cache 8000-cent total", "Statement cache"]
            ],
            result: 'The first read caches the raw ledger total of 8,000 cents.'
          },
          {
            moves: [
              ["Refund of 2000", "Never invalidates cached result", "Statement cache", "blocked"],
              ["Statement cache", "Still shows 8000", "Reader"]
            ],
            result: 'Missing invalidation leaves the old 8,000-cent total visible.'
          }
        ],
        state: {type: 'StatementResult', refundAppliedCents: 2000, invalidation: 'missing', visibleTotalCents: 8000}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Refund of 2000", "Mark total stale", "Dirty flag"]
            ],
            result: 'Applying the refund invalidates the previously materialized statement total.'
          },
          {
            moves: [
              ["Next statement read", "Recompute from current rows", "Statement"],
              ["Statement", "Return 6000 and clear flag", "Reader"]
            ],
            result: 'The next read recomputes the total to 6,000 cents.'
          }
        ],
        state: {type: 'StatementResult', refundAppliedCents: 2000, invalidation: 'performed', visibleTotalCents: 6000}
      }
    }
  },
  {
    id: 'double-buffer',
    title: "Publish the next closing view",
    action: 'Read a dashboard while a second closing image is prepared.',
    initial: {
      state: {type: 'Dashboard', snapshot: {version: 1, netCents: 8000}, nextNetCents: 16000},
      result: 'The dashboard publishes version 1 with an 8,000-cent total before preparing the next image.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Writer", "Store version 2 before amount", "Shared mutable snapshot"]
            ],
            result: 'Writing the new version field exposes version 2 before the new total is written.'
          },
          {
            moves: [
              ["Shared mutable snapshot", "Expose 2 with old total 8000", "Reader"]
            ],
            result: 'A partial update exposes version 2 with the old 8,000-cent amount.'
          }
        ],
        state: {type: 'DashboardResult', observedVersion: 2, observedNetCents: 8000, snapshotTorn: true}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Refresh begins", "Keep visible version 1 and 8000", "Active snapshot"],
              ["Refresh begins", "Build version 2 and 16000 separately", "Next snapshot"]
            ],
            result: 'A reader during refresh sees the complete old snapshot: version 1 and 8,000 cents.'
          },
          {
            moves: [
              ["Next snapshot", "Publish entire reference atomically", "Active snapshot"],
              ["Active snapshot", "Reader sees one complete version", "Reader"]
            ],
            result: 'A read returns the complete old image or the complete new 16,000-cent image.'
          }
        ],
        state: {type: 'DashboardResult', snapshots: [{version: 1, netCents: 8000}, {version: 2, netCents: 16000}], snapshotTorn: false}
      }
    }
  },
  {
    id: 'double-dispatch',
    title: "Choose the movement operation",
    action: 'Apply net and gross analysis to the same refund.',
    initial: {
      state: {type: 'Refund', id: 3, amountCents: 2000},
      result: 'Refund 3 carries an amount of 2,000 cents into both analyses.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Refund", "Read unsigned amount only", "Generic analysis"]
            ],
            result: 'Generic amount access sees 2,000 cents and does not retain the refund sign.'
          },
          {
            moves: [
              ["Generic analysis", "Lose negative sign for net", "Incorrect net result"]
            ],
            result: "Generic dispatch loses the refund's sign in the net analysis."
          }
        ],
        state: {type: 'DispatchResult', analysis: 'generic amount', refundCents: 2000, resultCents: 2000, signPreserved: false}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Refund", "Dispatch to Net's refund operation", "Net analysis"],
              ["Net analysis", "Return minus 2000", "Outcome"]
            ],
            result: 'Net dispatch uses the refund operation and returns minus 2,000 cents.'
          },
          {
            moves: [
              ["Refund", "Dispatch to GrossVolume's refund operation", "Gross analysis"],
              ["Gross analysis", "Return plus 2000", "Outcome"]
            ],
            result: 'Net returns minus 2,000 cents and gross returns 2,000 cents.'
          }
        ],
        state: {type: 'DispatchResult', refundCents: 2000, netCents: -2000, grossVolumeCents: 2000, signPreserved: true}
      }
    }
  },
  {
    id: 'flyweight',
    title: "Share participant metadata",
    action: 'Share participant metadata across a debit and a refund.',
    initial: {
      state: {type: 'InstitutionEntries', institution: 'PSP', debitCents: 8000, refundCents: 2000},
      result: 'A debit and refund belong to the same PSP institution and have different amounts.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Debit entry", "Store entire object under PSP key", "Whole-object pool"]
            ],
            result: 'The institution-keyed table stores the debit entry for PSP.'
          },
          {
            moves: [
              ["Whole-object pool", "Refund receives debit amount", "Incorrect refund"]
            ],
            result: 'Keying the whole transaction only by institution loses an individual amount.'
          }
        ],
        state: {type: 'FlyweightResult', institution: 'PSP', refundExpectedCents: 2000, lookupCents: 8000, amountLost: true}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Institution key PSP", "Reuse immutable metadata", "Flyweight pool"]
            ],
            result: 'Both entries reuse the same immutable PSP institution metadata.'
          },
          {
            moves: [
              ["Flyweight pool", "Share metadata, debit keeps 8000", "Debit entry"],
              ["Flyweight pool", "Share metadata, refund keeps 2000", "Refund entry"]
            ],
            result: 'Both movements share immutable institution metadata and preserve their separate 8,000- and 2,000-cent amounts.'
          }
        ],
        state: {type: 'FlyweightResult', institutionMetadataShared: true, debitCents: 8000, refundCents: 2000, amountsPreserved: true}
      }
    }
  },
  {
    id: 'game-loop',
    title: "Advance the simulated clock",
    action: 'Advance two virtual ticks then a third and compare using different wall times.',
    initial: {
      state: {type: 'SettlementClock', elapsedTicks: 0, dueAfterTicks: 3, settled: false, fixture: 'simulated lesson clock'},
      result: 'The simulated settlement fixture is pending at virtual tick 0 and is due after three ticks.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Settlement clock", "Read wall time", "Wall-clock fixture"]
            ],
            result: 'The wall-time fixture is false at its supplied UnixEpoch instant.'
          },
          {
            moves: [
              ["Wall-clock fixture", "Result changes with supplied time", "Non-replayable result"]
            ],
            result: 'The wall-clock fixture changes according to the machine time instead of the input ticks.'
          }
        ],
        state: {type: 'SettlementResult', fixture: 'simulated wall-time comparison', beforeDue: false, atDue: true, virtualTicksUsed: 0}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Virtual clock", "Apply first and second ticks", "Settlement update"],
              ["Settlement update", "Still pending", "Payment"]
            ],
            result: 'After two simulated ticks, the due callback has not settled the payment.'
          },
          {
            moves: [
              ["Virtual clock", "Apply third tick", "Settlement update"],
              ["Settlement update", "Settle due payment", "Payment"]
            ],
            result: 'The virtual fixture stays pending for two ticks and settles on the third.'
          }
        ],
        state: {type: 'SettlementResult', fixture: 'simulated lesson clock', elapsedTicks: 3, settled: true}
      }
    }
  },
  {
    id: 'iterator',
    title: "Read the next statement page",
    action: 'Page through a bounded statement window while inserting another row.',
    initial: {
      state: {type: 'StatementPages', ids: [2, 3, 4], pageSize: 2, cursor: 0},
      result: 'The page fixture starts with statement ids 2, 3, and 4 and a page size of two.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Offset pagination", "Return first page 2 and 3", "Statement client"]
            ],
            result: 'The first bounded window yields ids 2 and 3 before the list changes.'
          },
          {
            moves: [
              ["Insert IDs 1 and 5", "Shift row positions", "Offset pagination"],
              ["Offset pagination", "Next page repeats 3", "Statement client"]
            ],
            result: 'An offset over the changing order produces a different page.'
          }
        ],
        state: {type: 'PageResult', firstPage: [2, 3], changedList: [1, 2, 3, 4, 5], secondPage: [3, 4], repeatedIds: [3]}
      },
      reference: {
        steps: [
          {
            moves: [
              ["First iterator read", "Capture watermark, return 2 and 3", "Statement cursor"]
            ],
            result: 'The first bounded window yields ids 2 and 3 and retains its cursor.'
          },
          {
            moves: [
              ["Statement cursor", "Resume after 3 up to watermark 4", "Next page"],
              ["Next page", "Return 4 only", "Statement client"]
            ],
            result: 'The stable window yields rows 2 and 3, then row 4, without repetition.'
          }
        ],
        state: {type: 'PageResult', firstPage: [2, 3], secondPage: [4], insertedIds: [1, 5], repeatedIds: []}
      }
    }
  },
  {
    id: 'map-reduce',
    title: "Combine the partition totals",
    action: 'Place a redelivery in a different partition and reduce the same payment set.',
    initial: {
      state: {type: 'MovementPartitions', rows: ['Credit(1, 8000)', 'Credit(2, 8000)', 'Refund(3, 2000)', 'Credit(1, 8000)'], partitionSize: 2},
      result: 'The same four movements are split into two partitions, with payment 1 redelivered in the second.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Original P1 and redelivery", "Place duplicates in separate partitions", "Local reducers"]
            ],
            result: 'The redelivery of payment 1 is in a separate partition from its first delivery.'
          },
          {
            moves: [
              ["Local reducers", "Each partition counts its own P1", "Incorrect total 22000"]
            ],
            result: 'Deduplicating only within each part reports 22,000 cents.'
          }
        ],
        state: {type: 'ReduceResult', deduplication: 'within each partition', partitionCents: [16000, 6000], closingCents: 22000}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Partition results", "Group movement contributions by identity", "Global reducer"]
            ],
            result: 'The parallel reducer applies movement identity across partition results.'
          },
          {
            moves: [
              ["Global reducer", "Remove cross-partition repeat", "Net total 14000"]
            ],
            result: 'Global identity deduplication reports 14,000 cents.'
          }
        ],
        state: {type: 'ReduceResult', deduplication: 'global movement identity', closingCents: 14000, redeliveryCounted: false}
      }
    }
  },
  {
    id: 'pipeline',
    title: "Validate the closing inputs",
    action: 'Process a file with a malformed final row after two valid rows.',
    initial: {
      state: {type: 'ClosingImport', rows: ['8000', '-2000', 'invalid'], publishedClosings: []},
      result: 'The import fixture contains two valid rows followed by one malformed final row.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["First valid row", "Publish subtotal 8000 immediately", "Output"]
            ],
            result: 'Incremental parsing publishes the 8,000-cent partial total after the first row.'
          },
          {
            moves: [
              ["Second valid row", "Publish revised subtotal 6000", "Output"],
              ["Malformed final row", "Fails after publication", "Incremental parser"]
            ],
            result: 'Incremental publication emits partial totals of 8,000 and 6,000 cents.'
          }
        ],
        state: {type: 'ImportResult', error: 'FormatException', publishedClosingsCents: [8000, 6000], partialClosingPublished: true}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Entire file", "Parse and validate all rows", "Staging pipeline"]
            ],
            result: 'The importer parses the complete file before publishing a closing.'
          },
          {
            moves: [
              ["Malformed final row", "Fail pre-publication validation", "Staging pipeline"],
              ["Staging pipeline", "No incomplete statement published", "Output", "blocked"]
            ],
            result: 'The malformed file reports an error and publishes no closing.'
          }
        ],
        state: {type: 'ImportResult', error: 'FormatException', publishedClosingsCents: [], partialClosingPublished: false}
      }
    }
  },
  {
    id: 'spatial-partition',
    title: "Search across a cell boundary",
    action: 'Search around a point close to the cell boundary.',
    initial: {
      state: {type: 'SupportMap', cellSize: 10, points: [{name: 'west', x: 1, y: 1}, {name: 'east', x: 10, y: 1}], query: {x: 9, y: 1, radius: 2}},
      result: 'The search point is at x=9, one unit from the east point across the ten-unit cell boundary.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Query near east boundary", "Search center cell only", "Single-cell query"]
            ],
            result: 'The query point belongs to the cell beginning at x=0.'
          },
          {
            moves: [
              ["Single-cell query", "Miss adjacent east point", "Neighboring cell", "blocked"]
            ],
            result: 'Scanning only the current cell loses the nearby east location.'
          }
        ],
        state: {type: 'SpatialResult', searchedCells: ['x=0'], nearbyPointsReturned: [], omittedNearbyPoint: 'east'}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Search radius", "Intersect center and neighboring cell", "Spatial index"]
            ],
            result: 'The range checks cells neighboring the query point cell.'
          },
          {
            moves: [
              ["Spatial index", "Check exact distance for east point", "Result"]
            ],
            result: 'The range includes neighboring cells and returns the east location.'
          }
        ],
        state: {type: 'SpatialResult', searchedCells: ['x=0', 'x=10'], nearbyPointsReturned: ['east'], omittedNearbyPoint: null}
      }
    }
  },
  {
    id: 'update-method',
    title: "Run one simulation tick",
    action: 'Reverse the entity list and advance a single tick.',
    initial: {
      state: {type: 'SimPayment[]', entities: [{id: 1, dueAfterTicks: 3, settled: false}, {id: 2, dueAfterTicks: 1, settled: false}], elapsedTicks: 1, fixture: 'simulated lesson entities'},
      result: 'The simulated fixture has entity 1 due after three ticks and entity 2 due after one.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Tick 1", "Due entity chosen by position", "Original list"],
              ["Original list", "Select entity 1", "Result"]
            ],
            result: 'Using elapsed position as due work selects entity 1 in the original list.'
          },
          {
            moves: [
              ["Tick 1", "Position now refers to a different object", "Reversed list"],
              ["Reversed list", "Select entity 2", "Result"]
            ],
            result: 'Using list position changes which entity is updated.'
          }
        ],
        state: {type: 'UpdateResult', updateRule: 'list position', selectedOriginalOrder: [1], selectedReversedOrder: [2], orderIndependent: false}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Tick 1", "Pass elapsed time to each object", "Per-entity Update"]
            ],
            result: 'The one-tick update selects entity 2 because its due time is one tick.'
          },
          {
            moves: [
              ["Per-entity Update", "Only entity 2 has reached its own deadline", "Same due set after reorder"]
            ],
            result: 'The due entity remains entity 2 in either order.'
          }
        ],
        state: {type: 'UpdateResult', updateRule: 'entity due ticks', dueEntityIds: [2], orderIndependent: true}
      }
    }
  },
  {
    id: 'visitor',
    title: "Audit the mixed movement list",
    action: 'Compute the net closing for a list containing credits and refunds.',
    initial: {
      state: {type: 'Movement[]', rows: ['Credit(1, 8000)', 'Credit(2, 8000)', 'Refund(3, 2000)']},
      result: 'The closing fixture contains two 8,000-cent credits and one 2,000-cent refund.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Mixed movements", "Select credits only", "Single-kind sum"]
            ],
            result: 'Filtering movements to credits omits the refund.'
          },
          {
            moves: [
              ["Single-kind sum", "Omits refund", "Incorrect total 16000"]
            ],
            result: 'A credit-only calculation omits refunds and reports 16,000 cents.'
          }
        ],
        state: {type: 'VisitorResult', movementTypesIncluded: ['Credit'], omittedRefundId: 3, closingCents: 16000}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Credits", "Visit credit operation", "Net visitor"],
              ["Refund", "Visit refund operation", "Net visitor"]
            ],
            result: 'Net dispatch reaches the operation for each credit and refund.'
          },
          {
            moves: [
              ["Net visitor", "Apply signed contributions", "Net total 14000"]
            ],
            result: 'The movement-specific operations report 14,000 cents.'
          }
        ],
        state: {type: 'VisitorResult', movementTypesIncluded: ['Credit', 'Refund'], closingCents: 14000}
      }
    }
  }
];

export const lessons = Object.fromEntries(entries.map(experiment => [
  experiment.id, {experiments: [tracedExperiment(experiment)]}
]));
