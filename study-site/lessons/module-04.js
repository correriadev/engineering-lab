import {tracedExperiment} from '../simulation.js?v=9';

export const lessons = {
  "composite-entity": {
    experiments: [tracedExperiment({
      id: "composite-entity",
      title: "Composite entity",
      action: "Interrupt the aggregate save after inserting the header.",
      initial: {
        state: {
          type: "PaymentAndHold",
          paymentId: "P1",
          amountCents: 8099,
          headerCount: 0,
          holdCount: 0
        },
        result: "Payment P1 and its required hold are ready for an interrupted save."
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Aggregate writer", "Commit header separately", "Payment table"]
              ],
              result: "The split-commit fixture persists payment P1 before attempting its mandatory hold."
            },
            {
              moves: [
                ["Hold insert", "Break before child write", "Split operation"],
                ["Split operation", "P1 survives without hold", "Payment table"]
              ],
              result: "Separate commits leave a payment header without its hold."
            }
          ],
          state: {
            type: "PaymentAndHold",
            paymentId: "P1",
            headerCount: 1,
            holdCount: 0
          }
        },
        reference: {
          steps: [
            {
              moves: [
                ["Aggregate writer", "Insert header", "One SQLite transaction"],
                ["Mandatory hold insert", "IOException before commit", "One SQLite transaction"]
              ],
              result: "The aggregate write raises IOException while the child hold is being written."
            },
            {
              moves: [
                ["One SQLite transaction", "Roll back header and hold", "SQLite"]
              ],
              result: "Rollback leaves zero payment headers and holds; the foreign key rejects an orphan hold."
            },
            {
              moves: [
                ["Independent hold insert", "Foreign key rejects orphan", "SQLite"],
                ["SQLite", "No partial aggregate remains", "Reader"]
              ],
              result: "The failed write leaves no header or hold and an orphan hold is rejected."
            }
          ],
          state: {
            type: "PaymentAndHold",
            paymentId: "P1",
            headerCount: 0,
            holdCount: 0,
            orphanHold: "rejected"
          }
        }
      }
    })]
  },
  "dao-factory": {
    experiments: [tracedExperiment({
      id: "dao-factory",
      title: "DAO factory",
      action: "Mix a payment writer from one profile with hold storage from another.",
      initial: {
        state: {
          type: "StorageProfiles",
          paymentId: "P2",
          paymentProfile: "unrelated.db",
          holdProfile: "ledger.db"
        },
        result: "Payment and hold writers are ready with mismatched storage profiles."
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["PaymentDAO", "Insert P2 through wrong profile", "Unrelated database"]
              ],
              result: "P2 is inserted through a DAO connected to unrelated.db; ledger.db has no P2 payment."
            },
            {
              moves: [
                ["Hold writer", "P2 absent in target profile", "Ledger database"],
                ["Ledger database", "Foreign key rejection", "Hold writer"]
              ],
              result: "The hold write fails because the payment exists only in the other profile."
            }
          ],
          state: {
            type: "StorageProfiles",
            paymentProfile: "unrelated.db",
            ledgerPaymentCount: 0,
            otherPaymentCount: 1,
            holdWrite: "SqliteException"
          }
        },
        reference: {
          steps: [
            {
              moves: [
                ["Ledger profile", "Construct bound DAO family", "DAO factory"],
                ["DAO factory", "Bind writers to one SQLite profile", "Ledger session"]
              ],
              result: "The factory creates the payment, hold and outbox writers for the ledger profile."
            },
            {
              moves: [
                ["Ledger session", "Save payment, hold and outbox", "Ledger database"],
                ["Ledger database", "One outbox row visible", "Independent reader"]
              ],
              result: "Compatible writers share the transaction profile and persist one outbox record."
            }
          ],
          state: {
            type: "StorageProfiles",
            paymentProfile: "ledger.db",
            holdProfile: "ledger.db",
            outboxCount: 1
          }
        }
      }
    })]
  },
  "data-access-object": {
    experiments: [tracedExperiment({
      id: "data-access-object",
      title: "Data access object",
      action: "Query a party with a valid limit and then an invalid negative limit.",
      initial: {
        state: {
          type: "PaymentQuery",
          party: "B",
          validLimit: 1,
          invalidLimit: -1,
          matchingPayment: "P1",
          debits: 0
        },
        result: "Party B has one matching payment; bounded and invalid-limit queries are ready."
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Party query", "Find matching unconfirmed P1", "PaymentDAO"]
              ],
              result: "ByParty(B, 10) returns a matching unconfirmed payment P1."
            },
            {
              moves: [
                ["PaymentDAO", "Treat query match as authorization", "Incorrect settlement decision"]
              ],
              result: "The presence of a matching unconfirmed payment is mistaken for settlement eligibility."
            }
          ],
          state: {
            type: "PaymentQueryResult",
            matchingPayment: "P1",
            treatedAsEligible: true
          }
        },
        reference: {
          steps: [
            {
              moves: [
                ["Party B and limit 1", "Validate and query", "PaymentDAO"],
                ["PaymentDAO", "Return P1 only", "Caller"]
              ],
              result: "ByParty(B, 1) returns exactly P1 and ByParty(B, -1) throws ArgumentOutOfRangeException."
            },
            {
              moves: [
                ["Negative limit", "Reject invalid read", "PaymentDAO"],
                ["PaymentDAO", "Read path never creates a debit", "Ledger", "blocked"]
              ],
              result: "The bounded query reads the intended row, rejects the negative limit and produces no debit."
            }
          ],
          state: {
            type: "PaymentQueryResult",
            matchingPayments: ["P1"],
            negativeLimit: "ArgumentOutOfRangeException",
            debitCount: 0
          }
        }
      }
    })]
  },
  "data-mapper": {
    experiments: [tracedExperiment({
      id: "data-mapper",
      title: "Data mapper",
      action: "Store and reload an 8,000-cent payment with its identity and version.",
      initial: {
        state: {
          type: "PaymentRow",
          id: "P1",
          amountCents: 8000,
          version: 1
        },
        result: "Payment P1 with an 8,000-cent amount and version 1 is ready to map."
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Storage row", "Convert amount to whole reais", "Loose mapper"]
              ],
              result: "The fixture stores payment P1 and a whole-BRL SQL projection yields 80."
            },
            {
              moves: [
                ["Loose mapper", "Treat 80 as cents", "Incorrect domain entry"]
              ],
              result: "An amount converted to whole BRL and reused as cents becomes 80 instead of 8,000."
            }
          ],
          state: {
            type: "MappedPayment",
            id: "P1",
            amountCents: 80,
            version: 1
          }
        },
        reference: {
          steps: [
            {
              moves: [
                ["Payment object", "Map ID, cents and version", "SQLite row"]
              ],
              result: "The DAO reloads the stored Entry with its original identity and version."
            },
            {
              moves: [
                ["SQLite row", "Reconstruct equivalent object", "Domain entry"]
              ],
              result: "The mapped aggregate preserves the original identity, amount and version."
            }
          ],
          state: {
            type: "MappedPayment",
            id: "P1",
            amountCents: 8000,
            version: 1
          }
        }
      }
    })]
  },
  "identity-map": {
    experiments: [tracedExperiment({
      id: "identity-map",
      title: "Identity map",
      action: "Read the same identity twice, update it and start another unit of work.",
      initial: {
        state: {
          type: "PaymentSession",
          paymentId: "P1",
          initialVersion: 1,
          updatedVersion: 2
        },
        result: "Payment P1 at version 1 is ready for two identity-map sessions."
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Session one", "Cache P1 v1", "Identity map"]
              ],
              result: "Two reads in the first session return the same P1 object; the row is then updated to version 2."
            },
            {
              moves: [
                ["Identity map", "Reuse old session after update", "Stale v1 result"]
              ],
              result: "Reusing the first map across scopes exposes version 1 after the update."
            }
          ],
          state: {
            type: "PaymentSessionResult",
            sameObjectWithinScope: true,
            firstScopeVersion: 1,
            secondScopeVersion: 1
          }
        },
        reference: {
          steps: [
            {
              moves: [
                ["Read P1 twice", "Same P1 instance in one session", "First identity map"]
              ],
              result: "Reads inside the first session return the same P1 object at version 1."
            },
            {
              moves: [
                ["Updated payment row", "New session loads v2", "Second identity map"],
                ["First identity map", "Retains session snapshot v1", "First reader"]
              ],
              result: "Reads inside one scope share identity and the new scope sees version 2."
            }
          ],
          state: {
            type: "PaymentSessionResult",
            sameObjectWithinScope: true,
            firstScopeVersion: 1,
            secondScopeVersion: 2
          }
        }
      }
    })]
  },
  "lazy-loading": {
    experiments: [tracedExperiment({
      id: "lazy-loading",
      title: "Lazy loading",
      action: "List one hundred rows and open one row's details.",
      initial: {
        state: {
          type: "PaymentList",
          rowCount: 100,
          listingReads: 0,
          detailsOpened: false
        },
        result: "One hundred payment rows are ready to list; no details have been opened."
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["List of 100 IDs", "Load each detail", "Eager DAO reads"]
              ],
              result: "Eagerly reading each of the 100 payment IDs issues 100 detail queries."
            },
            {
              moves: [
                ["Open selected detail", "Requested read adds to eager reads", "101 detail reads"]
              ],
              result: "Eager iteration adds one query per row to the requested read."
            }
          ],
          state: {
            type: "PaymentListReads",
            listingReads: 100,
            detailReads: 1,
            totalReads: 101
          }
        },
        reference: {
          steps: [
            {
              moves: [
                ["List of 100 IDs", "Create lazy references", "Deferred entries"]
              ],
              result: "The fixture creates 100 deferred entries without increasing the database read count."
            },
            {
              moves: [
                ["Open one entry", "Query its detail on demand", "PaymentDAO"],
                ["PaymentDAO", "One detail read", "Caller"]
              ],
              result: "Listing triggers no detail queries and opening adds one."
            }
          ],
          state: {
            type: "PaymentListReads",
            listingReads: 0,
            detailReads: 1,
            totalReads: 1
          }
        }
      }
    })]
  },
  "metadata-mapping": {
    experiments: [tracedExperiment({
      id: "metadata-mapping",
      title: "Metadata mapping",
      action: "Read rows written before and after renaming the external identifier column.",
      initial: {
        state: {
          type: "WireRows",
          rows: [
            {oldId: "E1", externalId: null},
            {oldId: null, externalId: "E2"}
          ]
        },
        result: "Wire rows from both external-identifier schema generations are ready to read."
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Rows E1 and E2", "Read external_id only", "Column projection"]
              ],
              result: "The migrated fixture has E1 in old_id and E2 in external_id."
            },
            {
              moves: [
                ["Column projection", "Omits older identifier E1", "Incomplete results"]
              ],
              result: "Reading only one column hides a previously stored identifier."
            }
          ],
          state: {
            type: "MappedWireIds",
            identifiers: ["E2"],
            missingHistoricalId: "E1"
          }
        },
        reference: {
          steps: [
            {
              moves: [
                ["Historical row", "Resolve old_id through mapping", "Common identifier field"],
                ["Current row", "Resolve external_id through mapping", "Common identifier field"]
              ],
              result: "The explicit coalesce mapping selects old_id for the E1 row and external_id for E2."
            },
            {
              moves: [
                ["Common identifier field", "Return E1 and E2", "Reader"]
              ],
              result: "The mapping recovers both E1 and E2."
            }
          ],
          state: {
            type: "MappedWireIds",
            identifiers: ["E1", "E2"]
          }
        }
      }
    })]
  },
  "optimistic-offline-lock": {
    experiments: [tracedExperiment({
      id: "optimistic-offline-lock",
      title: "Optimistic offline lock",
      action: "Submit the second of two writes based on the original 10,000-cent balance.",
      initial: {
        state: {
          type: "WalletSnapshots",
          walletId: "A",
          availableCents: 10000,
          firstVersion: 0,
          secondVersion: 0
        },
        result: "Two sessions have loaded wallet A at the original 10,000-cent balance."
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["First session", "Commit reservation", "Wallet row"],
                ["Wallet row", "Second session keeps old snapshot", "Stale session"]
              ],
              result: "The first reservation commits; a stale session still holds the original version."
            },
            {
              moves: [
                ["Stale session", "Overwrite without version guard", "Incorrect 5000 balance"]
              ],
              result: "An unchecked stale write overwrites available funds with 5,000 cents."
            }
          ],
          state: {
            type: "WalletSnapshotResult",
            firstReservationCents: 8000,
            availableAfterFirstCents: 2000,
            staleWriteAccepted: true,
            finalAvailableCents: 5000
          }
        },
        reference: {
          steps: [
            {
              moves: [
                ["First session", "Compare v0 and reserve 8000", "Wallet row"],
                ["Wallet row", "Commit 2000 available at v1", "Current balance"]
              ],
              result: "The first session reserves 8,000 cents and advances wallet A to version 1."
            },
            {
              moves: [
                ["Stale session", "Submit write expecting v0", "Version guard"],
                ["Version guard", "Reject stale update", "Wallet row", "blocked"]
              ],
              result: "The first reservation advances the version and preserves 2,000 cents. The stale write is rejected."
            }
          ],
          state: {
            type: "WalletSnapshotResult",
            availableCents: 2000,
            version: 1,
            staleWriteAccepted: false
          }
        }
      }
    })]
  },
  "repository": {
    experiments: [tracedExperiment({
      id: "repository",
      title: "Repository",
      action: "Attempt a negative reservation through the aggregate boundary and then compare a direct write.",
      initial: {
        state: {
          type: "Wallet",
          walletId: "A",
          availableCents: 10000,
          requestedReservationCents: -8000
        },
        result: "Wallet A is ready for a negative reservation attempt."
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Negative reservation", "Subtract minus 8000 directly", "Wallet table"]
              ],
              result: "The direct SQL update subtracts negative 8,000 cents from wallet A."
            },
            {
              moves: [
                ["Wallet table", "Inflated balance 18000", "Reader"]
              ],
              result: "The direct write bypasses the rule and inflates available funds to 18,000 cents."
            }
          ],
          state: {
            type: "Wallet",
            walletId: "A",
            availableCents: 18000,
            boundaryBypassed: true
          }
        },
        reference: {
          steps: [
            {
              moves: [
                ["Negative reservation", "Enforce positive amount", "WalletRepository"]
              ],
              result: "The repository receives a reservation amount of negative 8,000 cents."
            },
            {
              moves: [
                ["WalletRepository", "Reject invalid amount", "Caller"],
                ["WalletRepository", "Skip database update", "Wallet table", "blocked"]
              ],
              result: "The repository rejects the negative reservation."
            }
          ],
          state: {
            type: "Wallet",
            walletId: "A",
            availableCents: 10000,
            error: "ArgumentOutOfRangeException"
          }
        }
      }
    })]
  },
  "serialized-entity": {
    experiments: [tracedExperiment({
      id: "serialized-entity",
      title: "Serialized entity",
      action: "Reopen a snapshot written before introducing a new version and after renaming a CLR type.",
      initial: {
        state: {
          type: "Snapshots",
          legacy: {id: "P1", party: "B", centavos: 8099},
          current: {id: "P1", party: "B", cents: 8099, version: 1}
        },
        result: "Legacy and current payment snapshots are ready to reopen."
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Stored type tag", "Resolve old CLR name", "Type loader"]
              ],
              result: "The old payload carries a runtime type identity from Legacy.Ledger.Reservation in Renamed.Assembly."
            },
            {
              moves: [
                ["Type loader", "Type name no longer resolves", "Deserialization failure"]
              ],
              result: "Persisted runtime identity cannot resolve the renamed type."
            }
          ],
          state: {
            type: "SnapshotReadResult",
            legacyTypeResolution: null,
            read: "failed"
          }
        },
        reference: {
          steps: [
            {
              moves: [
                ["Legacy payload", "Map centavos and default version", "SnapshotCodec"],
                ["SnapshotCodec", "Restore v0 entry", "Domain snapshot"]
              ],
              result: "The explicit reader maps legacy centavos into the current payment shape."
            },
            {
              moves: [
                ["Current payload", "Read current snapshot fields", "SnapshotCodec"],
                ["SnapshotCodec", "Restore current entry", "Domain snapshot"]
              ],
              result: "The explicit snapshot reader loads both formats and gives the legacy snapshot version 0."
            }
          ],
          state: {
            type: "SnapshotReadResult",
            legacyPayment: {id: "P1", party: "B", cents: 8099, version: 0},
            currentPayment: {id: "P1", party: "B", cents: 8099, version: 1}
          }
        }
      }
    })]
  },
  "serialized-lob": {
    experiments: [tracedExperiment({
      id: "serialized-lob",
      title: "Serialized LOB",
      action: "Find one payment discrepancy among the serialized envelopes.",
      initial: {
        state: {
          type: "SerializedDocuments",
          documentCount: 75,
          discrepancyId: "P36",
          indexedStatus: "divergent"
        },
        result: "Seventy-five serialized payment envelopes are ready to search."
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Status query", "Examine every serialized document", "Blob scan"]
              ],
              result: "The scan parses every serialized envelope to inspect its status field."
            },
            {
              moves: [
                ["Blob scan", "Parse 75 results to locate P36", "Matching document"]
              ],
              result: "Searching the blob-only data parses 75 documents."
            }
          ],
          state: {
            type: "DiscrepancySearch",
            selectedId: "P36",
            parsedDocuments: 75
          }
        },
        reference: {
          steps: [
            {
              moves: [
                ["Status query", "Use separately stored status", "Search index"]
              ],
              result: "The status index selects the row whose status is divergent."
            },
            {
              moves: [
                ["Search index", "Locate P36 directly", "Matching document"]
              ],
              result: "The index locates P36 and agrees with the scan."
            }
          ],
          state: {
            type: "DiscrepancySearch",
            selectedId: "P36",
            indexedId: "P36",
            scanId: "P36"
          }
        }
      }
    })]
  },
  "single-table-inheritance": {
    experiments: [tracedExperiment({
      id: "single-table-inheritance",
      title: "Single table inheritance",
      action: "Insert a payment carrying a refund-only original reference.",
      initial: {
        state: {
          type: "MovementRow",
          id: "X",
          kind: "payment",
          original: "P1"
        },
        result: "A payment row with a refund-only original reference is ready to insert."
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Payment X", "Include refund-only original ID", "Unchecked movement table"]
              ],
              result: "The copied table has no discriminator check and accepts payment X with original P1."
            },
            {
              moves: [
                ["Unchecked movement table", "Keep invalid hybrid row", "Reader"]
              ],
              result: "A loose table accepts the impossible hybrid row."
            }
          ],
          state: {
            type: "MovementInsertResult",
            table: "unchecked_moves",
            accepted: true,
            hybridRows: 1
          }
        },
        reference: {
          steps: [
            {
              moves: [
                ["Payment X", "Check discriminator-specific fields", "Single movement table"]
              ],
              result: "The discriminator rule requires payment rows to have a null original reference."
            },
            {
              moves: [
                ["Single movement table", "Reject payment with original ID", "Constraint error"]
              ],
              result: "The discriminator constraint rejects the row."
            }
          ],
          state: {
            type: "MovementInsertResult",
            table: "moves",
            accepted: false,
            error: "SqliteException"
          }
        }
      }
    })]
  },
  "table-inheritance": {
    experiments: [tracedExperiment({
      id: "table-inheritance",
      title: "Table inheritance",
      action: "Read a return through the common table and insert a return without a parent.",
      initial: {
        state: {
          type: "ReturnRow",
          id: "D1",
          cents: 2000,
          original: "P1",
          missingParentId: "missing"
        },
        result: "Return D1 and an orphan return insert are ready for the common-table read."
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Subtype with missing base", "Insert without foreign key", "Loose returns table"]
              ],
              result: "The fixture stores a return whose ID is missing from the common moves table."
            },
            {
              moves: [
                ["Loose returns table", "Expose orphan record", "Reader"]
              ],
              result: "The loose return table retains an orphan."
            }
          ],
          state: {
            type: "ReturnReadResult",
            orphanId: "missing",
            orphanRetained: true
          }
        },
        reference: {
          steps: [
            {
              moves: [
                ["Base movement", "Join through movement ID", "Joined return"],
                ["Return subtype", "Provide original payment ID", "Joined return"]
              ],
              result: "The common-table join reads return D1 with 2,000 cents."
            },
            {
              moves: [
                ["Joined return", "Read 2000 cents", "Reader"],
                ["Missing base row", "Block orphan through foreign key", "Return subtype"]
              ],
              result: "The join returns the correct amount and the foreign key rejects the orphan."
            }
          ],
          state: {
            type: "ReturnReadResult",
            id: "D1",
            cents: 2000,
            orphanInsert: "SqliteException"
          }
        }
      }
    })]
  },
  "table-module": {
    experiments: [tracedExperiment({
      id: "table-module",
      title: "Table module",
      action: "Reconcile a batch containing two participants on the same date.",
      initial: {
        state: {
          type: "ParticipantFeed",
          day: "2026-01-01",
          rows: [
            {party: "A", cents: 2},
            {party: "A", cents: 3},
            {party: "B", cents: 5}
          ]
        },
        result: "Participants A and B have same-date feed rows ready for reconciliation."
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Reconcile date", "Match every participant", "Feed update"]
              ],
              result: "A's two rows total 5 cents; a date-only update also matches B's 5-cent row."
            },
            {
              moves: [
                ["Feed update", "Mark A and B, total 10 cents", "Overbroad result"]
              ],
              result: "The date-only update marks both participants and sums 10 cents."
            }
          ],
          state: {
            type: "ReconciliationResult",
            matchedParticipants: ["A", "B"],
            matchedCents: 10
          }
        },
        reference: {
          steps: [
            {
              moves: [
                ["Reconcile date and A", "Filter by participant and date", "Table module"]
              ],
              result: "The update filters by party A and the shared date."
            },
            {
              moves: [
                ["Table module", "Update A only, total 5 cents", "Matched rows"]
              ],
              result: "The participant-scoped update sums 5 cents."
            }
          ],
          state: {
            type: "ReconciliationResult",
            matchedParticipants: ["A"],
            matchedCents: 5
          }
        }
      }
    })]
  },
  "unit-of-work": {
    experiments: [tracedExperiment({
      id: "unit-of-work",
      title: "Unit of work",
      action: "Abort a reservation before the transaction commits and retry it.",
      initial: {
        state: {
          type: "ReservationWrite",
          paymentId: "P1",
          amountCents: 8099,
          holdCount: 0,
          outboxCount: 0
        },
        result: "Reservation P1 is ready for an aborted write and retry."
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Reserve payment", "Commit hold separately", "Holds"]
              ],
              result: "Separate writes can persist the hold before the outbox write completes."
            },
            {
              moves: [
                ["Outbox write", "Fails after hold was saved", "Outbox"],
                ["Holds", "No matching message", "Independent reader"]
              ],
              result: "Separate commits can leave a hold with no outbox row."
            }
          ],
          state: {
            type: "ReservationWriteResult",
            holdCount: 1,
            outboxCount: 0,
            consistent: false
          }
        },
        reference: {
          steps: [
            {
              moves: [
                ["Reservation transaction", "Interrupt before outbox commit", "Rollback"],
                ["Rollback", "Independent read finds no hold", "Reader"]
              ],
              result: "The first aggregate write throws IOException and the independent connection sees no hold."
            },
            {
              moves: [
                ["Retry transaction", "Commit hold and outbox together", "SQLite"],
                ["SQLite", "One consistent joined pair", "Reader"]
              ],
              result: "Aborting leaves no hold. A retry persists one consistent hold-and-outbox pair."
            }
          ],
          state: {
            type: "ReservationWriteResult",
            holdCount: 1,
            outboxCount: 1,
            consistent: true
          }
        }
      }
    })]
  },
  "version-number": {
    experiments: [tracedExperiment({
      id: "version-number",
      title: "Version number",
      action: "Apply projection message v2 and then older v1.",
      initial: {
        state: {
          type: "PaymentProjection",
          paymentId: "P1",
          version: 0,
          cents: 8099
        },
        result: "Payment P1 is ready to receive projection messages v2 and v1."
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Update v2", "Writes 8000 cents", "Arrival-order projection"]
              ],
              result: "Message v2 writes 8,000 cents; the later v1 message carries a zero balance."
            },
            {
              moves: [
                ["Late v1", "Replace with stale zero", "Arrival-order projection"]
              ],
              result: "Arrival order replaces the value with the stale zero balance."
            }
          ],
          state: {
            type: "PaymentProjection",
            version: 1,
            cents: 0
          }
        },
        reference: {
          steps: [
            {
              moves: [
                ["Update v2", "Newer version accepted", "Version gate"],
                ["Version gate", "Save v2 with 8000", "Projection"]
              ],
              result: "The update predicate accepts v2 because it is newer than the stored version."
            },
            {
              moves: [
                ["Late v1", "Compare 1 with stored 2", "Version gate"],
                ["Version gate", "Ignore stale write", "Projection", "blocked"]
              ],
              result: "The version gate keeps the newer 8,000-cent value."
            }
          ],
          state: {
            type: "PaymentProjection",
            version: 2,
            cents: 8000
          }
        }
      }
    })]
  },
  "write-ahead-log": {
    experiments: [tracedExperiment({
      id: "write-ahead-log",
      title: "Write-ahead log",
      action: "Interrupt a write after logging it and recover twice.",
      initial: {
        state: {
          type: "JournalWrite",
          paymentId: "P1",
          amountCents: 8000,
          projectionCommitted: false
        },
        result: "An 8,000-cent journal entry is ready for an interrupted write and recovery."
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Payment P2", "Keep record only in memory", "Volatile writer"]
              ],
              result: "A volatile P2 record exists only in process memory before restart."
            },
            {
              moves: [
                ["Restart", "Lose volatile record", "Fresh writer"]
              ],
              result: "A volatile record disappears on restart."
            }
          ],
          state: {
            type: "JournalRecovery",
            paymentId: "P2",
            recoveredAmountCents: null
          }
        },
        reference: {
          steps: [
            {
              moves: [
                ["Payment P1", "Append and flush 8000-cent record", "File journal"],
                ["Interruption", "Stop before projection update", "Statement projection", "blocked"]
              ],
              result: "Appending P1 logs 8,000 cents before the simulated IOException."
            },
            {
              moves: [
                ["File journal", "Reopen and replay durable entry", "Statement projection"],
                ["Statement projection", "Both reads recover 8000", "Reader"]
              ],
              result: "Reopening the journal recovers the same 8,000-cent amount on both reads."
            }
          ],
          state: {
            type: "JournalRecovery",
            paymentId: "P1",
            firstReadCents: 8000,
            secondReadCents: 8000
          }
        }
      }
    })]
  }
};
