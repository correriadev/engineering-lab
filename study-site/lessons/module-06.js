import {tracedExperiment} from '../simulation.js?v=9';

const entries = [
  {
    "id": "active-object",
    "title": "Active Object",
    "action": "Block the first account command and queue a release behind it.",
    "initial": {
      "state": {
        "type": "MailboxCommands",
        "account": "A1",
        "queued": [
          "reserve",
          "release"
        ],
        "effects": []
      },
      "result": "Account A1 has a blocked reservation and a queued release."
    },
    "branches": {
      "counterexample": {
        "steps": [
          {
            moves: [
              ["Caller", "Queue blocked reserve and later release", "Account mailbox"],
              ["Caller", "Write effect directly", "Shared effects"]
            ],
            result: "The caller can append a bypass effect while the mailbox reservation is waiting."
          },
          {
            moves: [
              ["Account mailbox", "Reserve and release follow bypass", "Shared effects"]
            ],
            result: "Bypassing the mailbox applies an effect before the queued reservation."
          }
        ],
        "state": {
          "type": "MailboxEffects",
          "order": [
            "bypass",
            "reserve",
            "release"
          ]
        }
      },
      "reference": {
        "steps": [
          {
            moves: [
              ["Caller", "Enqueue reserve then release", "Account mailbox"]
            ],
            result: "The single-reader inbox accepts reserve before release."
          },
          {
            moves: [
              ["Account mailbox", "Run reserve first after signal", "Account state"],
              ["Account mailbox", "Then process release", "Account state"]
            ],
            result: "The mailbox runs reservation before the queued release."
          }
        ],
        "state": {
          "type": "MailboxEffects",
          "order": [
            "reserve",
            "release"
          ]
        }
      }
    }
  },
  {
    "id": "actor-model",
    "title": "Actor Model",
    "action": "Reserve 8,000 cents, recreate the actor and retry.",
    "initial": {
      "state": {
        "type": "AccountActor",
        "initialCents": 10000,
        "reservationCents": 8000,
        "journalCents": [],
        "availableCents": 10000
      },
      "result": "Account A1 has 10,000 cents and is ready for an 8,000-cent reservation."
    },
    "branches": {
      "counterexample": {
        "steps": [
          {
            moves: [
              ["Reserve 8000", "Mutate volatile account", "Original actor"]
            ],
            result: "The volatile account accepts 8,000 cents from a 10,000-cent balance."
          },
          {
            moves: [
              ["Restart", "No journal to restore hold", "Fresh actor"],
              ["Fresh actor", "Another reservation can pass", "Account state"]
            ],
            result: "A fresh volatile actor forgets the reservation and can accept it again."
          }
        ],
        "state": {
          "type": "ActorReservationResult",
          "acceptedReservations": 2,
          "lastAvailableCents": 2000
        }
      },
      "reference": {
        "steps": [
          {
            moves: [
              ["Reserve 8000", "Serialize update in account actor", "Account journal"]
            ],
            result: "The accepted 8,000-cent reservation is committed to the account journal."
          },
          {
            moves: [
              ["Account journal", "Replay committed reservation", "Recreated actor"],
              ["Recreated actor", "Restore 2000 available", "Account state"]
            ],
            result: "Replaying the journal restores the actor to 2,000 cents available."
          }
        ],
        "state": {
          "type": "ActorReservationResult",
          "journalCents": [
            8000
          ],
          "availableCents": 2000,
          "retryAccepted": false
        }
      }
    }
  },
  {
    "id": "async-method-invocation",
    "title": "Async Method Invocation",
    "action": "Start a lookup that fails after the caller returns.",
    "initial": {
      "state": {
        "type": "LookupCall",
        "paymentId": "P1",
        "response": "pending",
        "caller": "waiting"
      },
      "result": "Lookup P1 is pending while its response source is open."
    },
    "branches": {
      "counterexample": {
        "steps": [
          {
            moves: [
              ["Start lookup", "Pending response task", "Partner lookup"]
            ],
            result: "The lookup task is pending when the caller starts the same operation without retaining its task."
          },
          {
            moves: [
              ["Caller", "Discard task and report completion", "Premature success"],
              ["Partner lookup", "Later I/O failure has no awaiting caller", "Caller", "blocked"]
            ],
            result: "Discarding the task reports completion and hides the later failure."
          }
        ],
        "state": {
          "type": "LookupOutcome",
          "discardedCaller": "completed successfully",
          "queryError": "IOException",
          "errorObserved": false
        }
      },
      "reference": {
        "steps": [
          {
            moves: [
              ["Partner lookup", "Complete with IOException", "Retained task"]
            ],
            result: "The response source completes the retained lookup task with IOException."
          },
          {
            moves: [
              ["Retained task", "Await reports original I/O failure", "Caller"]
            ],
            result: "Awaiting the task observes the lookup error."
          }
        ],
        "state": {
          "type": "LookupOutcome",
          "queryError": "IOException",
          "errorObserved": true
        }
      }
    }
  },
  {
    "id": "balking",
    "title": "Balking",
    "action": "Start one batch twice and then start a distinct batch on the same day.",
    "initial": {
      "state": {
        "type": "BatchAdmissions",
        "batches": [
          "day/1",
          "day/2"
        ],
        "running": []
      },
      "result": "Two distinct batches for one day are ready to start."
    },
    "branches": {
      "counterexample": {
        "steps": [
          {
            moves: [
              ["Batch day/1", "Set one running flag for entire day", "Admission gate"]
            ],
            result: "The first batch starts under a shared day-level running key."
          },
          {
            moves: [
              ["Batch day/2", "Blocked by another batch's key", "Admission gate", "blocked"]
            ],
            result: "A day-level flag discards the distinct batch."
          }
        ],
        "state": {
          "type": "BatchAdmissionResult",
          "runningKeys": [
            "day"
          ],
          "secondBatchStarted": false
        }
      },
      "reference": {
        "steps": [
          {
            moves: [
              ["Batch day/1", "Admit and retain distinct key", "Active batches"],
              ["Repeat day/1", "Balk while already running", "Active batches", "blocked"]
            ],
            result: "The repeated day/1 start is refused while day/1 is running; day/2 has its own key."
          },
          {
            moves: [
              ["Batch day/2", "Admit separate key", "Active batches"],
              ["Completed day/1", "Clear key for next run", "Active batches"]
            ],
            result: "The repeat is rejected, the distinct batch runs, and the original can be restarted after completion."
          }
        ],
        "state": {
          "type": "BatchAdmissionResult",
          "day1RepeatStarted": false,
          "day2Started": true,
          "day1Restarted": true
        }
      }
    }
  },
  {
    "id": "callback",
    "title": "Callback",
    "action": "Start lookup A then B and deliver A's response last.",
    "initial": {
      "state": {
        "type": "CallbackLookups",
        "selectedPayment": "A",
        "statuses": {},
        "lateResponse": "settled"
      },
      "result": "Lookups A and B are ready before A's late response arrives."
    },
    "branches": {
      "counterexample": {
        "steps": [
          {
            moves: [
              ["Start lookup B", "Change global selection to B", "Current selection"]
            ],
            result: "A's late callback reads the mutable selected-payment value after lookup B starts."
          },
          {
            moves: [
              ["Late reply for A", "Read global selection", "Unbound callback"],
              ["Unbound callback", "Apply settled to B", "Wrong payment"]
            ],
            result: "Binding to the last lookup assigns settled to B."
          }
        ],
        "state": {
          "type": "CallbackResult",
          "statuses": {
            "B": "settled"
          },
          "A": "unchanged"
        }
      },
      "reference": {
        "steps": [
          {
            moves: [
              ["Start lookup A", "Capture original payment ID", "Bound callback"]
            ],
            result: "The response callback closes over payment A before lookup B starts."
          },
          {
            moves: [
              ["Late reply for A", "Run with captured identity A", "Bound callback"],
              ["Bound callback", "Settle A only", "Correct payment"]
            ],
            result: "The callback settles A and leaves B untouched."
          }
        ],
        "state": {
          "type": "CallbackResult",
          "statuses": {
            "A": "settled"
          },
          "B": "unchanged"
        }
      }
    }
  },
  {
    "id": "double-checked-locking",
    "title": "Double-Checked Locking",
    "action": "Race readers while building the external code table.",
    "initial": {
      "state": {
        "type": "Codebook",
        "readers": 32,
        "cached": false,
        "factoryCalls": 0,
        "expectedCode": 0,
        "expectedValue": "ok"
      },
      "result": "Thirty-two readers are ready for an uninitialized code table."
    },
    "branches": {
      "counterexample": {
        "steps": [
          {
            moves: [
              ["Initializer", "Publish table before inserting code 0", "Shared reference"]
            ],
            result: "A mutable table is visible before code 0 is inserted."
          },
          {
            moves: [
              ["Shared reference", "Read incomplete table", "Concurrent reader"]
            ],
            result: "Publishing a mutable table too early lets a reader observe missing data."
          }
        ],
        "state": {
          "type": "CodebookResult",
          "visibleBeforeInitialization": true,
          "code0": "missing"
        }
      },
      "reference": {
        "steps": [
          {
            moves: [
              ["Concurrent readers", "Recheck under lock", "Guarded factory"],
              ["Guarded factory", "Run initialization once", "Complete table"]
            ],
            result: "Concurrent readers enter the guarded initializer and only one calls the factory."
          },
          {
            moves: [
              ["Complete table", "Safely publish ready reference", "Readers"]
            ],
            result: "Exactly one initialization publishes the completed table."
          }
        ],
        "state": {
          "type": "CodebookResult",
          "factoryCalls": 1,
          "readersObserved": [
            "ok"
          ]
        }
      }
    }
  },
  {
    "id": "fork-join",
    "title": "Fork/Join",
    "action": "Split the three-line statement into two partitions and total it.",
    "initial": {
      "state": {
        "type": "StatementLines",
        "cents": [
          8000,
          -1000,
          2000
        ],
        "partitionCount": 2
      },
      "result": "Three statement lines totaling 9,000 cents are ready for partitioning."
    },
    "branches": {
      "counterexample": {
        "steps": [
          {
            moves: [
              ["Original rows", "Include negative boundary row", "First partition"],
              ["Original rows", "Include the same row again", "Second partition"]
            ],
            result: "The slices [8,000, -1,000] and [-1,000, 2,000] overlap at the negative boundary."
          },
          {
            moves: [
              ["First partition", "Add first subtotal", "Join"],
              ["Second partition", "Add overlapping subtotal", "Join"],
              ["Join", "Incorrect total 8000", "Result"]
            ],
            result: "Overlapping slices double-count the negative boundary and report 8,000 cents."
          }
        ],
        "state": {
          "type": "StatementTotal",
          "partitionCents": [
            7000,
            1000
          ],
          "totalCents": 8000
        }
      },
      "reference": {
        "steps": [
          {
            moves: [
              ["Original rows", "Take first half-open slice", "First partition"],
              ["Original rows", "Take disjoint final slice", "Second partition"]
            ],
            result: "Chunking the three lines produces disjoint partitions [8,000, -1,000] and [2,000]."
          },
          {
            moves: [
              ["First partition", "Return subtotal 7000", "Join"],
              ["Second partition", "Return subtotal 2000", "Join"],
              ["Join", "Total 9000", "Result"]
            ],
            result: "Disjoint partitions join to 9,000 cents."
          }
        ],
        "state": {
          "type": "StatementTotal",
          "partitionCents": [
            7000,
            2000
          ],
          "totalCents": 9000
        }
      }
    }
  },
  {
    "id": "guarded-suspension",
    "title": "Guarded Suspension",
    "action": "Wait on an empty channel, try another account operation and cancel the wait.",
    "initial": {
      "state": {
        "type": "GuardedRead",
        "queuedRows": [],
        "accountLock": "available",
        "cancellation": "not requested"
      },
      "result": "An empty channel read is ready while the account lock is available."
    },
    "branches": {
      "counterexample": {
        "steps": [
          {
            moves: [
              ["Empty channel read", "Hold account lock while suspended", "Semaphore"]
            ],
            result: "The unsafe version keeps the account lock while waiting for a channel row."
          },
          {
            moves: [
              ["Other account operation", "Cannot acquire held lock", "Semaphore", "blocked"]
            ],
            result: "Holding the account lock during the wait prevents another operation from acquiring it."
          }
        ],
        "state": {
          "type": "GuardedReadResult",
          "accountLockAvailable": false,
          "reader": "waiting"
        }
      },
      "reference": {
        "steps": [
          {
            moves: [
              ["Empty channel read", "Wait on queue readiness", "Channel waiter"],
              ["Semaphore", "Still available to other operation", "Account operation"]
            ],
            result: "The empty channel read waits with a cancellation token and leaves the account semaphore available."
          },
          {
            moves: [
              ["Cancel wait", "Complete pending read with cancellation", "Channel waiter"]
            ],
            result: "Waiting leaves the lock available and responds to cancellation."
          }
        ],
        "state": {
          "type": "GuardedReadResult",
          "accountLockAvailable": true,
          "reader": "OperationCanceledException"
        }
      }
    }
  },
  {
    "id": "half-sync-half-async",
    "title": "Half-Sync/Half-Async",
    "action": "Queue a second message while the only transactional worker is occupied.",
    "initial": {
      "state": {
        "type": "TransactionalWorker",
        "workerSlots": 1,
        "messages": 2,
        "openTransactions": 0
      },
      "result": "One worker slot is occupied while a second message waits."
    },
    "branches": {
      "counterexample": {
        "steps": [
          {
            moves: [
              ["Async intake", "Open transactions for both arrivals", "Transaction counter"]
            ],
            result: "Both messages reach the input queue while only one worker slot is available."
          },
          {
            moves: [
              ["Transaction counter", "Two active before capacity check", "Occupied worker"]
            ],
            result: "Opening transactions on receipt consumes a second transaction before a slot is available."
          }
        ],
        "state": {
          "type": "WorkerAdmissionResult",
          "openTransactions": 2,
          "activeWorkers": 1
        }
      },
      "reference": {
        "steps": [
          {
            moves: [
              ["Async intake", "Leave second action queued", "Admission boundary"],
              ["Admission boundary", "Run first in the only slot", "Worker"]
            ],
            result: "The second action waits until the occupied worker slot is released."
          },
          {
            moves: [
              ["First job completes", "Release slot", "Admission boundary"],
              ["Admission boundary", "Admit second and only then open transaction", "Worker"]
            ],
            result: "The second transaction opens only after the first completes."
          }
        ],
        "state": {
          "type": "WorkerAdmissionResult",
          "openTransactions": 2,
          "maximumActiveWorkers": 1
        }
      }
    }
  },
  {
    "id": "leader-followers",
    "title": "Leader-Followers",
    "action": "Hold a worker's task while another item arrives.",
    "initial": {
      "state": {
        "type": "WorkerQueue",
        "jobs": [
          "first",
          "second"
        ],
        "firstTask": "held",
        "completed": 0
      },
      "result": "The first worker task is held while a second task waits in the queue."
    },
    "branches": {
      "counterexample": {
        "steps": [
          {
            moves: [
              ["Current leader", "Accept first job, retain leadership", "Worker A"]
            ],
            result: "The first worker accepts its task and begins processing it."
          },
          {
            moves: [
              ["Ready job", "Follower cannot take lead", "Worker B", "blocked"]
            ],
            result: "Retaining leadership throughout the work prevents a second receiver from acquiring leadership."
          }
        ],
        "state": {
          "type": "LeaderFollowerResult",
          "secondTaskAccepted": false,
          "firstTask": "held"
        }
      },
      "reference": {
        "steps": [
          {
            moves: [
              ["Worker A", "Hand off leadership before awaiting work", "Worker B"]
            ],
            result: "The worker releases the leadership semaphore before awaiting its task."
          },
          {
            moves: [
              ["Worker B", "Accept and finish second ready job", "Event source"],
              ["Worker A", "First job still waiting", "Pending work"]
            ],
            result: "The follower accepts another task before the first completes."
          }
        ],
        "state": {
          "type": "LeaderFollowerResult",
          "secondTaskAccepted": true,
          "secondTaskCompleted": true,
          "firstTask": "held"
        }
      }
    }
  },
  {
    "id": "lockable-object",
    "title": "Lockable Object",
    "action": "Race reservations for one account, then use an independent replica.",
    "initial": {
      "state": {
        "type": "AccountReplicas",
        "balanceCents": 10000,
        "reservationCents": 8000,
        "replicas": 1
      },
      "result": "Two 8,000-cent reservations are ready against a 10,000-cent account."
    },
    "branches": {
      "counterexample": {
        "steps": [
          {
            moves: [
              ["Two callers", "Reserve through same lock", "Account instance"]
            ],
            result: "The account object's lock serializes two reservations on that same instance."
          },
          {
            moves: [
              ["Independent replica", "Accepts another hold using its own lock", "Replica state"]
            ],
            result: "Assuming process-local locks coordinate replicas permits another reservation on the replica."
          }
        ],
        "state": {
          "type": "AccountReplicaResult",
          "sameInstanceAccepted": 1,
          "replicaAccepted": true
        }
      },
      "reference": {
        "steps": [
          {
            moves: [
              ["Two callers", "Serialize check and write", "Account lock"]
            ],
            result: "The account instance's gate protects its shared 10,000-cent balance."
          },
          {
            moves: [
              ["Account lock", "Admit one hold against local balance", "Account state"],
              ["Account lock", "Reject competing reservation", "Other caller"]
            ],
            result: "The single account object's lock permits one reservation inside its own boundary."
          }
        ],
        "state": {
          "type": "AccountReplicaResult",
          "sameInstanceAccepted": 1,
          "balanceAfterAcceptedCents": 2000
        }
      }
    }
  },
  {
    "id": "master-worker",
    "title": "Master-Worker",
    "action": "Lose a worker after assigning partition 7 and request reassignment.",
    "initial": {
      "state": {
        "type": "Partitions",
        "pending": [
          7
        ],
        "assigned": {}
      },
      "result": "Partition 7 is ready for assignment to a worker."
    },
    "branches": {
      "counterexample": {
        "steps": [
          {
            moves: [
              ["Partition 7", "Assign and prematurely mark complete", "Worker A"]
            ],
            result: "Partition 7 is removed from pending work when it is dispatched to worker a."
          },
          {
            moves: [
              ["Worker A disappears", "Coordinator cannot recover lost partition", "Pending queue", "blocked"]
            ],
            result: "Acknowledging at dispatch makes the lost partition unavailable for retry."
          }
        ],
        "state": {
          "type": "PartitionResult",
          "pending": [],
          "assigned": {},
          "retryPartition": null
        }
      },
      "reference": {
        "steps": [
          {
            moves: [
              ["Lost worker assignment", "Return unacknowledged partition 7", "Pending queue"]
            ],
            result: "When worker a is lost, partition 7 returns to the pending queue."
          },
          {
            moves: [
              ["Pending queue", "Reassign partition 7", "Worker B"],
              ["Worker B", "Acknowledge only after processing", "Coordinator"]
            ],
            result: "Partition 7 returns to the queue, is reassigned and stays complete after acknowledgment."
          }
        ],
        "state": {
          "type": "PartitionResult",
          "reassignedWorker": "b",
          "completedPartition": 7,
          "nextAssignment": null
        }
      }
    }
  },
  {
    "id": "monitor",
    "title": "Monitor",
    "action": "Give two readers one readiness signal for a single row.",
    "initial": {
      "state": {
        "type": "PageQueue",
        "rows": [
          7
        ],
        "readers": 2,
        "ready": true
      },
      "result": "One row, page 7, is ready while two readers are waiting."
    },
    "branches": {
      "counterexample": {
        "steps": [
          {
            moves: [
              ["Ready signal", "Both readers treat signal as a reservation", "Unsynchronized readers"]
            ],
            result: "The first reader removes page 7 from the unsynchronized queue."
          },
          {
            moves: [
              ["Reader 1", "Dequeue page 7", "Queue"],
              ["Reader 2", "Dequeue empty queue and fail", "Queue"]
            ],
            result: "Treating the signal as data lets the second reader dequeue from an empty queue."
          }
        ],
        "state": {
          "type": "PageReadResult",
          "firstReader": 7,
          "secondReader": "InvalidOperationException"
        }
      },
      "reference": {
        "steps": [
          {
            moves: [
              ["Readiness notification", "Wake waiter to recheck", "Monitor lock"]
            ],
            result: "A readiness signal wakes readers to check the protected queue."
          },
          {
            moves: [
              ["Monitor lock", "Dequeue one page 7", "Reader 1"],
              ["Monitor lock", "No second page available", "Reader 2"]
            ],
            result: "Readers recheck availability and only one gets row 7."
          }
        ],
        "state": {
          "type": "PageReadResult",
          "firstReader": 7,
          "secondReader": "empty"
        }
      }
    }
  },
  {
    "id": "object-pool",
    "title": "Object Pool",
    "action": "Return a used export buffer and rent it to the next client.",
    "initial": {
      "state": {
        "type": "ExportBuffer",
        "firstByte": 42,
        "pooled": false,
        "nextClient": "waiting"
      },
      "result": "An export buffer with byte 42 is ready to return to the pool."
    },
    "branches": {
      "counterexample": {
        "steps": [
          {
            moves: [
              ["First renter", "Return buffer still containing byte 42", "Unchecked pool"]
            ],
            result: "The unsafe pool stores the returned byte array without clearing its first byte."
          },
          {
            moves: [
              ["Unchecked pool", "Rent same buffer with old receipt byte", "Next renter"]
            ],
            result: "The next client sees the previous value 42."
          }
        ],
        "state": {
          "type": "PooledBufferResult",
          "sameBuffer": true,
          "firstByte": 42
        }
      },
      "reference": {
        "steps": [
          {
            moves: [
              ["First renter", "Return buffer", "Export buffer pool"],
              ["Export buffer pool", "Clear bytes first", "Reusable buffer"]
            ],
            result: "Returning the buffer clears its bytes before placing it in the pool."
          },
          {
            moves: [
              ["Reusable buffer", "Same instance with zeroed contents", "Next renter"]
            ],
            result: "The same buffer can be reused with cleared contents."
          }
        ],
        "state": {
          "type": "PooledBufferResult",
          "sameBuffer": true,
          "firstByte": 0
        }
      }
    }
  },
  {
    "id": "producer-consumer",
    "title": "Producer-Consumer",
    "action": "Write two rows into a one-slot channel while the consumer is paused.",
    "initial": {
      "state": {
        "type": "RowChannel",
        "capacity": 1,
        "rows": [],
        "consumer": "paused",
        "writes": [
          7,
          8
        ]
      },
      "result": "A one-slot channel is empty while its consumer is paused."
    },
    "branches": {
      "counterexample": {
        "steps": [
          {
            moves: [
              ["Producer", "Enqueue row 7", "Unbounded channel"]
            ],
            result: "An unbounded channel accepts row 7 while the consumer is paused."
          },
          {
            moves: [
              ["Producer", "Enqueue row 8 while reader paused", "Unbounded channel"]
            ],
            result: "The unbounded queue accepts both rows during the pause."
          }
        ],
        "state": {
          "type": "RowWriteResult",
          "acceptedRows": [
            7,
            8
          ],
          "queuedRows": [
            7,
            8
          ]
        }
      },
      "reference": {
        "steps": [
          {
            moves: [
              ["Producer", "Fill only slot with row 7", "Bounded channel"],
              ["Producer", "Row 8 waits or reports full", "Bounded channel", "blocked"]
            ],
            result: "The bounded channel accepts row 7 and reports row 8 unavailable at capacity one."
          },
          {
            moves: [
              ["Consumer", "Read row 7 and free slot", "Bounded channel"],
              ["Producer", "Submit row 8 after read", "Bounded channel"]
            ],
            result: "The second write waits for or reports full until the first row is consumed."
          }
        ],
        "state": {
          "type": "RowWriteResult",
          "secondWriteBeforeRead": false,
          "consumedRow": 7,
          "secondWriteAfterRead": true,
          "queuedRows": [
            8
          ]
        }
      }
    }
  },
  {
    "id": "promise",
    "title": "Promise",
    "action": "Complete a lookup with a result, a timeout or cancellation.",
    "initial": {
      "state": {
        "type": "LookupPromise",
        "resultCase": "settled",
        "timeoutCase": "TimeoutException",
        "cancellationCase": "OperationCanceledException"
      },
      "result": "The lookup promise is ready to resolve, time out or cancel."
    },
    "branches": {
      "counterexample": {
        "steps": [
          {
            moves: [
              ["Lookup timeout", "Fault returned task", "Callback adapter"]
            ],
            result: "The callback adapter can carry a settled result or a TimeoutException."
          },
          {
            moves: [
              ["Timeout handler", "Substitute Settled", "Caller"]
            ],
            result: "A timeout handler reports settled as a successful result."
          }
        ],
        "state": {
          "type": "LookupPromiseResult",
          "result": "settled",
          "timeout": "settled",
          "cancellation": "OperationCanceledException"
        }
      },
      "reference": {
        "steps": [
          {
            moves: [
              ["Callback adapter", "Complete task with value, fault, or cancellation", "Task"]
            ],
            result: "The callback adapter completes with a value, an exception or cancellation."
          },
          {
            moves: [
              ["Task", "Await observes the original outcome", "Caller"]
            ],
            result: "Result, timeout and cancellation remain distinct outcomes."
          }
        ],
        "state": {
          "type": "LookupPromiseResult",
          "result": "settled",
          "timeout": "TimeoutException",
          "cancellation": "OperationCanceledException"
        }
      }
    }
  },
  {
    "id": "reactor",
    "title": "Reactor",
    "action": "Block one handler on I/O and present a second ready callback.",
    "initial": {
      "state": {
        "type": "ReadyCallbacks",
        "first": "waiting for I/O",
        "second": "ready",
        "seen": 0
      },
      "result": "One callback waits for I/O while another callback is ready."
    },
    "branches": {
      "counterexample": {
        "steps": [
          {
            moves: [
              ["Ready queue", "Await first pending I/O", "Serial dispatcher"]
            ],
            result: "The serial loop awaits the first callback before invoking the ready callback."
          },
          {
            moves: [
              ["Serial dispatcher", "Second ready callback never starts yet", "Handler B", "blocked"]
            ],
            result: "A serial dispatch loop prevents the second callback from running."
          }
        ],
        "state": {
          "type": "CallbackDispatchResult",
          "secondCallbackSeen": false
        }
      },
      "reference": {
        "steps": [
          {
            moves: [
              ["Ready queue", "Dispatch both ready callbacks", "Reactor"],
              ["Reactor", "Start waiting handler", "Handler A"],
              ["Reactor", "Start other ready handler", "Handler B"]
            ],
            result: "Dispatch invokes both callbacks before awaiting their combined completion."
          },
          {
            moves: [
              ["Handler B", "Finish while A still waits", "Dispatcher"]
            ],
            result: "The second callback runs while the first operation is waiting."
          }
        ],
        "state": {
          "type": "CallbackDispatchResult",
          "secondCallbackSeen": true
        }
      }
    }
  },
  {
    "id": "thread-pool-executor",
    "title": "Thread-Pool Executor",
    "action": "Submit eight export jobs while workers are blocked.",
    "initial": {
      "state": {
        "type": "ExportJobs",
        "submitted": 8,
        "workerSlots": 2,
        "blocked": true,
        "active": 0
      },
      "result": "Eight export jobs are ready while workers await release."
    },
    "branches": {
      "counterexample": {
        "steps": [
          {
            moves: [
              ["Export batch", "Start all eight immediately", "Unbounded runner"]
            ],
            result: "Eight jobs are submitted directly without waiting for executor capacity."
          },
          {
            moves: [
              ["Unbounded runner", "Eight jobs occupy capacity", "Shared resource"]
            ],
            result: "Unbounded submission starts eight jobs in the fixture."
          }
        ],
        "state": {
          "type": "ExportJobResult",
          "activeBeforeRelease": 8,
          "totalJobs": 8
        }
      },
      "reference": {
        "steps": [
          {
            moves: [
              ["Export batch", "Submit eight, admit two", "Bounded executor"],
              ["Bounded executor", "Two jobs use slots", "Active workers"]
            ],
            result: "The bounded executor admits two jobs into its two worker slots."
          },
          {
            moves: [
              ["Active workers", "Release slots", "Bounded executor"],
              ["Bounded executor", "Drain queued work with same bound", "Active workers"]
            ],
            result: "The bounded executor starts two jobs and drains the remainder after release."
          }
        ],
        "state": {
          "type": "ExportJobResult",
          "activeBeforeRelease": 2,
          "completedAfterRelease": 8
        }
      }
    }
  },
  {
    "id": "thread-specific-storage",
    "title": "Thread-Specific Storage",
    "action": "Resume the same lookup on a different thread.",
    "initial": {
      "state": {
        "type": "LookupContext",
        "paymentId": "P1",
        "threadLocal": "P1",
        "asyncLocal": "P1",
        "resumeThread": "new"
      },
      "result": "Lookup P1 is ready to resume on another thread."
    },
    "branches": {
      "counterexample": {
        "steps": [
          {
            moves: [
              ["Origin thread", "Store payment ID only here", "ThreadLocal"]
            ],
            result: "A new thread begins the operation without the originating thread's local storage."
          },
          {
            moves: [
              ["Destination thread", "Own storage has no P1", "Resumed operation"]
            ],
            result: "The new thread's local storage has no payment identity."
          }
        ],
        "state": {
          "type": "ThreadContextResult",
          "threadLocal": null
        }
      },
      "reference": {
        "steps": [
          {
            moves: [
              ["Origin thread", "Capture AsyncLocal P1", "ExecutionContext"]
            ],
            result: "The logical operation context captures AsyncLocal payment identity P1."
          },
          {
            moves: [
              ["ExecutionContext", "Restore logical ID on destination thread", "Resumed operation"]
            ],
            result: "The logical operation context still carries P1."
          }
        ],
        "state": {
          "type": "ThreadContextResult",
          "asyncLocal": "P1"
        }
      }
    }
  }
];

export const lessons = Object.fromEntries(entries.map(experiment => [
  experiment.id, {experiments: [tracedExperiment(experiment)]}
]));
