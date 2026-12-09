import {tracedExperiment} from '../simulation.js?v=9';

export const lessons = {
  "adapter": {
    experiments: [tracedExperiment({
      id: "adapter",
      title: "Adapter",
      action: "Feed a new or unrecognized participant code to both mappings.",
      initial: {
        state: {
          type: "StatusMappingInput",
          code: "REV2",
          knownCodes: ["SET", "REJ"]
        },
        result: "Participant code REV2 is ready for status mapping."
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Provider status codes", "Known SET and REJ map normally", "Direct switch"]
              ],
              result: "The fixture maps SET to Settled and REJ to Rejected; REV2 is the unrecognized code."
            },
            {
              moves: [
                ["Unrecognized REV2", "Falls through to settled", "Incorrect settlement"]
              ],
              result: "The default branch treats the code as settled."
            }
          ],
          state: {
            type: "StatusMappingResult",
            code: "REV2",
            outcome: "Settled"
          }
        },
        reference: {
          steps: [
            {
              moves: [
                ["Partner REV2", "Translate at boundary", "Status adapter"]
              ],
              result: "The participant fixture expects REV2 to map to Outcome.Unknown."
            },
            {
              moves: [
                ["Status adapter", "Preserve unknown outcome", "Application result"]
              ],
              result: "The boundary preserves a non-settled result for an unrecognized code."
            }
          ],
          state: {
            type: "StatusMappingResult",
            code: "REV2",
            outcome: "Unknown"
          }
        }
      }
    })]
  },
  "anti-corruption-layer": {
    experiments: [tracedExperiment({
      id: "anti-corruption-layer",
      title: "Anti-corruption layer",
      action: "Translate equivalent results from two participant protocols.",
      initial: {
        state: {
          type: "ProviderResponses",
          providerA: {endToEndId: "E1", amountCents: 8000, status: "SET"},
          providerB: {endToEndId: "E1", amount: "80.00", status: "approved"}
        },
        result: "Equivalent E1 responses from both participant protocols are ready."
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Provider A", "Pass SET directly", "Shared domain rule"],
                ["Provider B", "Pass approved directly", "Shared domain rule"]
              ],
              result: "The provider vocabularies are SET and approved for the same E1 payment."
            },
            {
              moves: [
                ["Shared domain rule", "Foreign vocabulary changes outcome", "Divergent results"]
              ],
              result: "Passing the external vocabulary directly into the domain gives a different outcome."
            }
          ],
          state: {
            type: "NormalizedResults",
            providerAOutcome: "Settled",
            providerBOutcome: "Unknown",
            equal: false
          }
        },
        reference: {
          steps: [
            {
              moves: [
                ["Provider A", "Normalize SET and 8000 cents", "Provider A adapter"],
                ["Provider A adapter", "Emit canonical E1", "Settlement model"]
              ],
              result: "Provider A maps E1, 8,000 cents and SET to the internal result."
            },
            {
              moves: [
                ["Provider B", "Normalize approved and R$80.00", "Provider B adapter"],
                ["Provider B adapter", "Same canonical E1", "Settlement model"]
              ],
              result: "Both inputs become the same internal result."
            }
          ],
          state: {
            type: "NormalizedResults",
            providerA: {endToEndId: "E1", amountCents: 8000, outcome: "Settled"},
            providerB: {endToEndId: "E1", amountCents: 8000, outcome: "Settled"},
            equal: true
          }
        }
      }
    })]
  },
  "business-delegate": {
    experiments: [tracedExperiment({
      id: "business-delegate",
      title: "Business delegate",
      action: "Update the destination for a payment key from B to C and resolve it in the app and portal.",
      initial: {
        state: {
          type: "DestinationDirectory",
          key: "payee@lab",
          destination: "B",
          channels: ["app", "portal"]
        },
        result: "Both channels are ready to resolve payee@lab."
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Directory B", "Copy once", "Portal cache"]
              ],
              result: "The app and portal begin from payee@lab mapped to B; the portal has a copied directory."
            },
            {
              moves: [
                ["Live directory", "App reads updated C", "Payer app"],
                ["Portal cache", "Portal still reads B", "Portal"]
              ],
              result: "The copied portal directory still returns B."
            }
          ],
          state: {
            type: "ChannelDestinations",
            key: "payee@lab",
            app: "C",
            portal: "B"
          }
        },
        reference: {
          steps: [
            {
              moves: [
                ["Payer app", "Delegate key lookup", "DestinationDelegate"],
                ["Portal", "Delegate same key lookup", "DestinationDelegate"]
              ],
              result: "The fixture creates app and portal resolvers from the same delegate."
            },
            {
              moves: [
                ["DestinationDelegate", "Read current key mapping", "Live directory"],
                ["Live directory", "C for both channels", "DestinationDelegate"]
              ],
              result: "Both channels resolve C through the same delegate."
            }
          ],
          state: {
            type: "ChannelDestinations",
            key: "payee@lab",
            app: "C",
            portal: "C"
          }
        }
      }
    })]
  },
  "context-object": {
    experiments: [tracedExperiment({
      id: "context-object",
      title: "Context object",
      action: "Interleave lookups with correlation IDs trace-a and trace-b.",
      initial: {
        state: {
          type: "CallContext",
          firstCorrelationId: "trace-a",
          secondCorrelationId: "trace-b",
          gate: "closed"
        },
        result: "Two interleaved lookups are ready with separate correlation IDs."
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Lookup A", "Set trace-a", "Shared context"]
              ],
              result: "The fixture starts with trace-a and starts a second lookup carrying trace-b."
            },
            {
              moves: [
                ["Lookup B", "Overwrite with trace-b", "Shared context"],
                ["Shared context", "A now observes trace-b", "Lookup A"]
              ],
              result: "The later write to shared context changes both observed IDs to trace-b."
            }
          ],
          state: {
            type: "CorrelationResults",
            earlierLookup: "trace-b",
            laterLookup: "trace-b"
          }
        },
        reference: {
          steps: [
            {
              moves: [
                ["Lookup A", "Carry trace-a before await", "Context A"],
                ["Lookup B", "Carry trace-b before await", "Context B"]
              ],
              result: "Each Observe call receives its own context before awaiting the shared gate."
            },
            {
              moves: [
                ["Context A", "Resume with trace-a", "Lookup A"],
                ["Context B", "Resume with trace-b", "Lookup B"]
              ],
              result: "Each lookup retains its own correlation ID."
            }
          ],
          state: {
            type: "CorrelationResults",
            earlierLookup: "trace-a",
            laterLookup: "trace-b"
          }
        }
      }
    })]
  },
  "data-transfer-object": {
    experiments: [tracedExperiment({
      id: "data-transfer-object",
      title: "Data transfer object",
      action: "Serialize a row containing a synthetic private key for a payment lookup.",
      initial: {
        state: {
          type: "StoredPayment",
          id: "P1",
          cents: 8000,
          reservationKey: "private-key"
        },
        result: "Stored payment P1 is ready to serialize for a lookup."
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Storage row", "Includes internal reservation key", "Direct serializer"]
              ],
              result: "The stored row contains P1, 8,000 cents and the synthetic private-key value."
            },
            {
              moves: [
                ["Direct serializer", "Sends storage fields to caller", "Exposed response"]
              ],
              result: "Serializing the entire row includes the private key."
            }
          ],
          state: {
            type: "PaymentResponse",
            id: "P1",
            cents: 8000,
            reservationKey: "private-key"
          }
        },
        reference: {
          steps: [
            {
              moves: [
                ["Storage row", "Select P1 and 8000 cents", "PaymentView"]
              ],
              result: "The DTO projects the stored payment into the public Id and Cents fields."
            },
            {
              moves: [
                ["PaymentView", "Serialize only Id and Cents", "Public response"]
              ],
              result: "The response contains only the agreed identity and cents fields."
            }
          ],
          state: {
            type: "PaymentResponse",
            fields: ["Cents", "Id"],
            id: "P1",
            cents: 8000
          }
        }
      }
    })]
  },
  "dynamic-proxy": {
    experiments: [tracedExperiment({
      id: "dynamic-proxy",
      title: "Dynamic proxy",
      action: "Cancel an instrumented participant lookup.",
      initial: {
        state: {
          type: "ParticipantLookup",
          endToEndId: "E1",
          cancellation: "already cancelled",
          stubOutcome: "Settled"
        },
        result: "A cancelled E1 lookup is ready for the tracing proxy."
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Caller", "Invoke a canceled lookup", "Tracing proxy"],
                ["Tracing proxy", "Forward to status target", "Partner stub"]
              ],
              result: "The proxy wraps a StatusStub whose normal lookup result is Settled."
            },
            {
              moves: [
                ["Cancellation error", "Swallow and substitute success", "Suppressing wrapper"],
                ["Suppressing wrapper", "Report settled", "Caller"]
              ],
              result: "Suppression returns a settled result after cancellation."
            }
          ],
          state: {
            type: "LookupObservation",
            observedCalls: ["Lookup"],
            cancellationPropagated: false,
            outcome: "Settled"
          }
        },
        reference: {
          steps: [
            {
              moves: [
                ["Caller", "Invoke Lookup", "Dynamic proxy"],
                ["Dynamic proxy", "Record method name", "Trace log"]
              ],
              result: "The fixture wraps the stub and records invoked interface method names."
            },
            {
              moves: [
                ["Partner stub", "Throw canceled operation", "Dynamic proxy"],
                ["Dynamic proxy", "Propagate original cancellation", "Caller"]
              ],
              result: "The proxy records the lookup and propagates cancellation."
            }
          ],
          state: {
            type: "LookupObservation",
            observedCalls: ["Lookup"],
            cancellationPropagated: true,
            exception: "OperationCanceledException"
          }
        }
      }
    })]
  },
  "facade": {
    experiments: [tracedExperiment({
      id: "facade",
      title: "Facade",
      action: "Look up a settled payment whose receipt is unavailable.",
      initial: {
        state: {
          type: "PaymentLookup",
          endToEndId: "E1",
          status: "Settled",
          receipt: null
        },
        result: "Settled payment E1 is ready with no receipt available."
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Status port", "Settled", "Receipt facade"],
                ["Receipt lookup", "No document", "Receipt facade"]
              ],
              result: "The StatusStub returns Settled and the receipt lookup returns null."
            },
            {
              moves: [
                ["Receipt facade", "Substitute fabricated receipt", "Caller"]
              ],
              result: "The response fabricates a receipt."
            }
          ],
          state: {
            type: "PaymentSummary",
            endToEndId: "E1",
            outcome: "Settled",
            receipt: "received"
          }
        },
        reference: {
          steps: [
            {
              moves: [
                ["Status port", "Settled", "QueryFacade"],
                ["Receipt lookup", "No document", "QueryFacade"]
              ],
              result: "The result reports a settled payment with the receipt unavailable."
            },
            {
              moves: [
                ["QueryFacade", "Settled status, receipt absent", "Caller"]
              ],
              result: "The result reports a settled payment with the receipt unavailable."
            }
          ],
          state: {
            type: "PaymentSummary",
            endToEndId: "E1",
            outcome: "Settled",
            receipt: null
          }
        }
      }
    })]
  },
  "gateway": {
    experiments: [tracedExperiment({
      id: "gateway",
      title: "Gateway",
      action: "Retry an 8,000-cent instruction after the response is lost after settlement.",
      initial: {
        state: {
          type: "SettlementInstruction",
          endToEndId: "E1",
          cents: 8000,
          externalResults: []
        },
        result: "An 8,000-cent E1 instruction is ready for a lost-response retry."
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Settlement send", "Commit first 8000 cents", "Partner ledger"],
                ["Partner ledger", "Reply lost after commit", "Caller", "blocked"]
              ],
              result: "CommitThenLoseResponse records the first 8,000-cent settlement, then throws TimeoutException."
            },
            {
              moves: [
                ["Caller", "Retry under a new ID", "Gateway"],
                ["Gateway", "Another effect, total 16000", "Partner ledger"]
              ],
              result: "Retrying with a new identity creates another result and totals 16,000 cents."
            }
          ],
          state: {
            type: "GatewayResults",
            instructionCount: 2,
            totalCents: 16000,
            retryIdentity: "new identity"
          }
        },
        reference: {
          steps: [
            {
              moves: [
                ["Settlement send E1", "Commit E1 once", "Partner ledger"],
                ["Partner ledger", "Reply lost after commit", "Gateway", "blocked"]
              ],
              result: "The first E1 send commits before its simulated response loss."
            },
            {
              moves: [
                ["Gateway", "Look up stable E1", "Partner ledger"],
                ["Partner ledger", "Return the existing 8000-cent result", "Gateway"]
              ],
              result: "Reusing E1 resolves the original settlement and keeps one instruction."
            }
          ],
          state: {
            type: "GatewayResults",
            instructionCount: 1,
            totalCents: 8000,
            retryIdentity: "E1"
          }
        }
      }
    })]
  },
  "proxy": {
    experiments: [tracedExperiment({
      id: "proxy",
      title: "Proxy",
      action: "Look up two different receipts, repeat an authorized read and try a forbidden read.",
      initial: {
        state: {
          type: "ReceiptRequests",
          requests: [
            {document: "A", receiptId: "P1", owner: "A"},
            {document: "B", receiptId: "P2", owner: "B"},
            {document: "A", receiptId: "P1", owner: "B"}
          ]
        },
        result: "Two receipt reads and one forbidden owner request are ready."
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Owner A requests P1", "Fetch and cache without a key", "Global cache"]
              ],
              result: "The fixture repeats an authorized A/P1 read and then requests B/P2 for owner B."
            },
            {
              moves: [
                ["Owner B requests P2", "Gets cached P1", "Global cache"],
                ["Global cache", "Different document has same cache slot", "Wrong receipt"]
              ],
              result: "A global cache key mixes the two receipts."
            }
          ],
          state: {
            type: "ReceiptAccessResults",
            firstReceipt: "receipt:P1",
            secondReceipt: "receipt:P1",
            forbiddenRead: "unchecked"
          }
        },
        reference: {
          steps: [
            {
              moves: [
                ["Authorized caller", "Verify owner before cache access", "ReceiptProxy"],
                ["ReceiptProxy", "Reuse P1 for owner A", "Owner and document cache"]
              ],
              result: "Repeating Get(A, P1, A) returns the cached receipt after one read."
            },
            {
              moves: [
                ["ReceiptProxy", "Keep P2 in a different entry", "Owner and document cache"],
                ["ReceiptProxy", "Deny mismatched owner", "Forbidden lookup", "blocked"]
              ],
              result: "Authorized repeats use the cache, different receipts remain distinct and the forbidden read is rejected."
            }
          ],
          state: {
            type: "ReceiptAccessResults",
            firstReceipt: "receipt:P1",
            secondReceipt: "receipt:P2",
            authorizedReadCount: 1,
            forbiddenRead: "UnauthorizedAccessException"
          }
        }
      }
    })]
  },
  "separated-interface": {
    experiments: [tracedExperiment({
      id: "separated-interface",
      title: "Separated interface",
      action: "Connect another lookup adapter to the same consumer.",
      initial: {
        state: {
          type: "LookupConsumer",
          endToEndId: "E1",
          implementations: ["WireStatusPort", "StatusStub"]
        },
        result: "The consumer is ready to query either status implementation."
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Query consumer", "Takes concrete type", "StatusStub"]
              ],
              result: "The fixture shows a consumer signature that accepts StatusStub directly."
            },
            {
              moves: [
                ["WireStatusPort", "Cannot satisfy concrete constructor parameter", "Query consumer", "blocked"]
              ],
              result: "A simulator-specific parameter rejects the independent adapter."
            }
          ],
          state: {
            type: "LookupContractResult",
            consumerParameter: "StatusStub",
            wireAdapterAccepted: false
          }
        },
        reference: {
          steps: [
            {
              moves: [
                ["Query consumer", "Depend on contract", "IStatusPort"],
                ["WireStatusPort", "Implements port", "IStatusPort"]
              ],
              result: "WireStatusPort and StatusStub both implement the consumer's IStatusPort contract."
            },
            {
              moves: [
                ["StatusStub", "Implements same port", "IStatusPort"],
                ["IStatusPort", "Either implementation returns status", "Query consumer"]
              ],
              result: "Both implementations satisfy the consumer's lookup contract."
            }
          ],
          state: {
            type: "LookupContractResult",
            consumerParameter: "IStatusPort",
            wireAdapterOutcome: "Settled",
            stubOutcome: "Settled"
          }
        }
      }
    })]
  },
  "service-stub": {
    experiments: [tracedExperiment({
      id: "service-stub",
      title: "Service stub",
      action: "Return a timeout, a rejection and a payload missing required settlement information.",
      initial: {
        state: {
          type: "WireResponses",
          sequence: [
            "TimeoutException",
            "E1 rejected with extra field v=2",
            "missing endToEndId and amountCents"
          ]
        },
        result: "Independent timeout, rejection and malformed response examples are ready."
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Stub queue", "Supply timeout then rejection", "Wire status adapter"]
              ],
              result: "The queued wire fixture returns a timeout, then a rejected E1 payload with extra field v=2."
            },
            {
              moves: [
                ["Self-consistent stub", "Accept invalid wire fixture", "Misleading result"]
              ],
              result: "A self-consistent stub can treat the malformed payload as an accepted fixture."
            }
          ],
          state: {
            type: "WireContractResult",
            timeout: "TimeoutException",
            validOutcome: "Rejected",
            malformedPayload: "accepted by stub"
          }
        },
        reference: {
          steps: [
            {
              moves: [
                ["Controlled responses", "Timeout and explicit rejection", "Wire status adapter"]
              ],
              result: "The independent examples keep the timeout distinct from the valid rejected response."
            },
            {
              moves: [
                ["Independent malformed payload", "Validate required fields", "SettlementReader"],
                ["SettlementReader", "Reject invalid payload", "Contract test"]
              ],
              result: "The independent contract reader rejects the malformed payload and controlled failures stay distinguishable."
            }
          ],
          state: {
            type: "WireContractResult",
            timeout: "TimeoutException",
            validOutcome: "Rejected",
            malformedPayload: "JsonException"
          }
        }
      }
    })]
  },
  "tolerant-reader": {
    experiments: [tracedExperiment({
      id: "tolerant-reader",
      title: "Tolerant reader",
      action: "Read an envelope with an extra field and another envelope missing its identity.",
      initial: {
        state: {
          type: "SettlementEnvelopes",
          valid: {endToEndId: "E1", amountCents: 8000, status: "settled", newField: true},
          missingIdentity: {amountCents: 8000, status: "settled"}
        },
        result: "A complete envelope with an extra field and an envelope missing identity are ready."
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Incomplete envelope", "Read status only", "Loose JSON reader"]
              ],
              result: "The valid fixture has E1, 8,000 cents, settled status and an extra newField."
            },
            {
              moves: [
                ["Loose JSON reader", "Report settled without E1", "Uncorrelated result"]
              ],
              result: "A permissive reader returns a settled status even when the identity is absent."
            }
          ],
          state: {
            type: "SettlementReadResults",
            extraFieldAccepted: true,
            missingIdentityOutcome: "Settled"
          }
        },
        reference: {
          steps: [
            {
              moves: [
                ["Extended envelope", "Ignore added field and keep E1", "SettlementReader"]
              ],
              result: "The reader returns Settled for the envelope that includes E1 and tolerates newField."
            },
            {
              moves: [
                ["Missing E1", "Required identity validation", "SettlementReader"],
                ["SettlementReader", "Reject incomplete envelope", "Caller"]
              ],
              result: "The added field is accepted and the missing identity is rejected."
            }
          ],
          state: {
            type: "SettlementReadResults",
            extraFieldAccepted: true,
            missingIdentityError: "JsonException"
          }
        }
      }
    })]
  },
  "virtual-proxy": {
    experiments: [tracedExperiment({
      id: "virtual-proxy",
      title: "Virtual proxy",
      action: "List the receipt page and open the same receipt twice.",
      initial: {
        state: {
          type: "ReceiptPage",
          receiptIds: 100,
          targetReceipt: "77",
          reads: 0
        },
        result: "A page of 100 receipt references is ready; receipt 77 has not been loaded."
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["100 receipt IDs", "Fetch every document", "Eager list"]
              ],
              result: "The fixture contains 100 IDs, and eagerly fetching them performs 100 document reads."
            },
            {
              moves: [
                ["Eager list", "Open causes another read, 101 total", "Storage"]
              ],
              result: "Listing eagerly produces 101 reads in the lesson fixture."
            }
          ],
          state: {
            type: "ReceiptPageReads",
            listingReads: 100,
            openReads: 1,
            totalReads: 101
          }
        },
        reference: {
          steps: [
            {
              moves: [
                ["100 receipt IDs", "Create unresolved references, zero reads", "VirtualReceipt list"]
              ],
              result: "Building 100 VirtualReceipt objects performs zero reads in the fixture."
            },
            {
              moves: [
                ["Open P77 twice", "Load once", "VirtualReceipt P77"],
                ["VirtualReceipt P77", "Return cached receipt on second open", "Caller"]
              ],
              result: "Listing triggers zero reads and both opens share one receipt read."
            }
          ],
          state: {
            type: "ReceiptPageReads",
            listingReads: 0,
            repeatedOpenReads: 1,
            totalReads: 1,
            receipt: "receipt:77"
          }
        }
      }
    })]
  }
};
