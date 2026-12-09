import {tracedExperiment} from '../simulation.js?v=9';

export const lessons = {
  "bytecode": {
    experiments: [tracedExperiment({
      id: "bytecode",
      title: "Bytecode",
      action: "Evaluate a compiled policy and then introduce an unknown instruction.",
      initial: {
        state: {
            "type": "PolicyInput",
            "amountCents": 100000,
            "unknownOpcode": "omitted-check"
          },
        result: "A 100,000-cent input and an unknown instruction are ready."
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Unknown opcode", "Omitted-check", "Permissive VM"]
              ],
              result: "The fixture’s permissive interpreter returns true for omitted-check at 100,000 cents."
            },
            {
              moves: [
                ["Permissive VM", "Returns true for 100000 cents", "Incorrect approval"]
              ],
              result: "The permissive interpreter treats the unknown instruction as approval."
            }
          ],
          state: {
            "type": "PolicyDecision",
            "amountCents": 100000,
            "allowed": true
          }
        },
        reference: {
          steps: [
            {
              moves: [
                ["Rule expression", "Compile", "Bytecode"],
                ["Bytecode", "Same decisions as direct evaluation", "Strict VM"]
              ],
              result: "Compiled and direct evaluation agree for 0, 1, 7,999, 8,000 and 8,001 cents."
            },
            {
              moves: [
                ["Unknown opcode", "Reject invalid instruction", "Strict VM"],
                ["Strict VM", "Format error", "Caller"]
              ],
              result: "Valid compiled rules agree with direct evaluation. The unknown instruction is rejected."
            }
          ],
          state: {
            "type": "PolicyDecision",
            "error": "FormatException",
            "amountCents": 100000
          }
        }
      }
    })]
  },
  "chain-of-responsibility": {
    experiments: [tracedExperiment({
      id: "chain-of-responsibility",
      title: "Chain of responsibility",
      action: "Check 8,000 cents and then 8,001 cents against the balance and limit chain.",
      initial: {
        state: {
            "type": "PaymentRequest",
            "paymentId": "P1",
            "amountCents": 8001,
            "balanceLimitCents": 10000,
            "policyLimitCents": 8000
          },
        result: "Payment P1 for 8,001 cents is ready for review."
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Request for 8001 cents", "Funds check passes", "Funds handler"]
              ],
              result: "The 10,000-cent funds check returns no rejection for 8,001 cents."
            },
            {
              moves: [
                ["Funds handler", "Ends chain without testing limit", "Incorrect approval"]
              ],
              result: "The chain without the limit check approves 8,001 cents."
            }
          ],
          state: {
            "type": "ReviewResult",
            "amountCents": 8001,
            "rejection": null
          }
        },
        reference: {
          steps: [
            {
              moves: [
                ["Request for 8000 cents", "Positive amount", "Amount handler"],
                ["Amount handler", "Forward request", "Funds handler"],
                ["Funds handler", "Forward request", "Limit handler"]
              ],
              result: "The positive-amount check passes before balance and limit checks."
            },
            {
              moves: [
                ["Limit handler", "8000 passes", "Approved request"],
                ["Limit handler", "8001 is rejected", "Limit error"]
              ],
              result: "The limit boundary passes and the amount above it reports the limit rejection."
            }
          ],
          state: {
            "type": "ReviewResult",
            "amountCents": 8001,
            "rejection": "limit"
          }
        }
      }
    })]
  },
  "collecting-parameter": {
    experiments: [tracedExperiment({
      id: "collecting-parameter",
      title: "Collecting parameter",
      action: "Scan two payments with invalid amount or destination fields.",
      initial: {
        state: {
            "type": "PaymentBatch",
            "payments": [
              {
                "id": "P1",
                "amountCents": 0
              },
              {
                "id": "P2",
                "destination": "",
                "amountCents": 0
              }
            ]
          },
        result: "Two payment fixtures are ready for validation."
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Payment P1", "Reports amount issue", "Field-name set"],
                ["Payment P2", "Reports amount and destination", "Field-name set"]
              ],
              result: "The fixture has P1 amount, P2 amount and P2 destination issues; distinct fields collapse the amount owners."
            },
            {
              moves: [
                ["Field-name set", "Two distinct labels without owners", "Error report"]
              ],
              result: "Keeping only distinct field names loses which payment owns each error."
            }
          ],
          state: {
            "type": "ValidationReport",
            "fields": [
              "amount",
              "destination"
            ]
          }
        },
        reference: {
          steps: [
            {
              moves: [
                ["Payment P1", "Append P1 and amount", "Shared issue accumulator"]
              ],
              result: "The first collected issue is P1 amount, preserving its payment identifier."
            },
            {
              moves: [
                ["Payment P2", "Append P2 amount and destination", "Shared issue accumulator"],
                ["Shared issue accumulator", "Preserve all three pairs", "Error report"]
              ],
              result: "The report preserves all three payment-and-field pairs."
            }
          ],
          state: {
            "type": "ValidationReport",
            "issues": [
              {
                "paymentId": "P1",
                "field": "amount"
              },
              {
                "paymentId": "P2",
                "field": "amount"
              },
              {
                "paymentId": "P2",
                "field": "destination"
              }
            ]
          }
        }
      }
    })]
  },
  "combinator": {
    experiments: [tracedExperiment({
      id: "combinator",
      title: "Combinator",
      action: "Evaluate an inactive account whose remaining inputs are valid.",
      initial: {
        state: {
            "type": "PaymentRequest",
            "paymentId": "P1",
            "destination": "B",
            "amountCents": 8000,
            "active": false
          },
        result: "An inactive 8,000-cent payment with destination B is ready."
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Inactive request", "Valid destination is true", "OR policy"]
              ],
              result: "The destination branch makes the fixture’s inactive request pass the OR predicate."
            },
            {
              moves: [
                ["OR policy", "Accept despite inactive account", "Incorrect approval"]
              ],
              result: "An OR composition allows the inactive request."
            }
          ],
          state: {
            "type": "EligibilityDecision",
            "active": false,
            "allowed": true
          }
        },
        reference: {
          steps: [
            {
              moves: [
                ["Inactive request", "Active check returns false", "AND policy"],
                ["Inactive request", "Amount and destination pass", "AND policy"]
              ],
              result: "The required active predicate is false for this fixture."
            },
            {
              moves: [
                ["AND policy", "All required predicates must pass", "Request declined"]
              ],
              result: "The composed AND policy rejects the request and matches the complete truth table."
            }
          ],
          state: {
            "type": "EligibilityDecision",
            "active": false,
            "allowed": false,
            "truthTableCases": 12
          }
        }
      }
    })]
  },
  "currying": {
    experiments: [tracedExperiment({
      id: "currying",
      title: "Currying",
      action: "Apply the same payment to two configured amount limits.",
      initial: {
        state: {
            "type": "PaymentRequest",
            "paymentId": "P1",
            "amountCents": 8000,
            "limitsCents": [
              10000,
              2000
            ]
          },
        result: "Payment P1 is ready for two amount limits."
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Shared limit 10000", "Read current setting", "Earlier predicate"]
              ],
              result: "The bound predicate accepts P1 while the shared limit is 10,000 cents."
            },
            {
              moves: [
                ["Shared limit 2000", "Earlier predicate now reads 2000", "Earlier predicate"],
                ["Earlier predicate", "Same request now fails", "Payment decision"]
              ],
              result: "A shared mutable limit changes the earlier policy after reconfiguration."
            }
          ],
          state: {
            "type": "LimitResult",
            "sharedLimitCents": 2000,
            "earlierPolicyAllowed": false
          }
        },
        reference: {
          steps: [
            {
              moves: [
                ["Limit 10000", "Bind once", "Daytime predicate"],
                ["Limit 2000", "Bind separately", "Overnight predicate"]
              ],
              result: "The daytime policy accepts P1 and the overnight 2,000-cent policy rejects it."
            },
            {
              moves: [
                ["Daytime predicate", "Accept 8000", "Payment decisions"],
                ["Overnight predicate", "Reject 8000", "Payment decisions"]
              ],
              result: "Each partially applied policy keeps its own limit and returns its own result."
            }
          ],
          state: {
            "type": "LimitResults",
            "daytimeAllowed": true,
            "overnightAllowed": false
          }
        }
      }
    })]
  },
  "decorator": {
    experiments: [tracedExperiment({
      id: "decorator",
      title: "Decorator",
      action: "Run one lookup with a transient first failure and a successful retry.",
      initial: {
        state: {
            "type": "TransientLookup",
            "attempts": 0,
            "firstAttempt": "TimeoutException"
          },
        result: "A lookup that fails once and then succeeds is ready."
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Outer measurement", "Count operation once", "Retrying wrapper"],
                ["Retrying wrapper", "First call times out", "Transport"]
              ],
              result: "The first transport attempt throws TimeoutException and the retry succeeds."
            },
            {
              moves: [
                ["Retrying wrapper", "Second call succeeds", "Transport"],
                ["Outer measurement", "Reports one attempt", "Telemetry"]
              ],
              result: "Counting only the logical operation reports one attempt."
            }
          ],
          state: {
            "type": "Telemetry",
            "transportAttempts": 2,
            "observations": 1
          }
        },
        reference: {
          steps: [
            {
              moves: [
                ["Retrying wrapper", "First attempt", "Measuring decorator"],
                ["Measuring decorator", "Count attempt before timeout", "Transport"]
              ],
              result: "The first measured transport call throws TimeoutException before retry."
            },
            {
              moves: [
                ["Retrying wrapper", "Second attempt", "Measuring decorator"],
                ["Measuring decorator", "Count successful attempt", "Transport"],
                ["Measuring decorator", "Reports two attempts", "Telemetry"]
              ],
              result: "The telemetry around each transport call reports two attempts."
            }
          ],
          state: {
            "type": "Telemetry",
            "transportAttempts": 2,
            "observations": 2
          }
        }
      }
    })]
  },
  "domain-model": {
    experiments: [tracedExperiment({
      id: "domain-model",
      title: "Domain model",
      action: "Reserve and confirm a payment, then try to release an already consumed hold.",
      initial: {
        state: {
            "type": "Wallet",
            "availableCents": 10000,
            "heldCents": 0,
            "debitedCents": 0
          },
        result: "A 10,000-cent wallet is ready to reserve and confirm."
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Completed reservation flow", "Valid balance buckets", "Exposed balance fields"]
              ],
              result: "Adding 2,000 to available after the valid sequence makes the recorded total 12,000 cents."
            },
            {
              moves: [
                ["Direct field write", "Add another 2000 available", "Exposed balance fields"],
                ["Exposed balance fields", "Total grows to 12000", "Incorrect wallet"]
              ],
              result: "An unrestricted balance write can violate conservation."
            }
          ],
          state: {
            "type": "WalletBalances",
            "availableCents": 6000,
            "heldCents": 0,
            "debitedCents": 6000,
            "totalCents": 12000
          }
        },
        reference: {
          steps: [
            {
              moves: [
                ["Wallet", "Reserve 8000, confirm 6000, release 2000", "Valid balance buckets"]
              ],
              result: "After reserve 8,000, confirm 6,000 and release 2,000, balances are 4,000 available, 0 held and 6,000 debited."
            },
            {
              moves: [
                ["Repeated release", "Reject already-consumed hold", "Wallet"],
                ["Wallet", "4000 available, 0 held, 6000 debited", "Valid balance buckets"]
              ],
              result: "The invalid release is rejected. The available, held and debited amounts remain 4,000, 0 and 6,000 cents."
            }
          ],
          state: {
            "type": "WalletBalances",
            "availableCents": 4000,
            "heldCents": 0,
            "debitedCents": 6000,
            "error": "InvalidOperationException"
          }
        }
      }
    })]
  },
  "filterer": {
    experiments: [tracedExperiment({
      id: "filterer",
      title: "Filterer",
      action: "Filter the same discrepancy list by participant and then by date.",
      initial: {
        state: {
            "type": "Divergences",
            "rows": [
              {
                "participant": "A",
                "date": "2026-01-01",
                "id": "1"
              },
              {
                "participant": "B",
                "date": "2026-01-02",
                "id": "2"
              }
            ]
          },
        result: "Two divergence rows are ready for independent queries."
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Participant filter", "Remove B from the source", "Shared list"]
              ],
              result: "Filtering the shared list to A leaves one row and removes participant B."
            },
            {
              moves: [
                ["Shared list", "Date query can no longer see B", "Missing result"]
              ],
              result: "Filtering shared data removes a row needed by the date query."
            }
          ],
          state: {
            "type": "FilteredRows",
            "participantRows": [
              "1"
            ],
            "dateRows": []
          }
        },
        reference: {
          steps: [
            {
              moves: [
                ["Base discrepancy set", "Filter for A into a new view", "Participant view"]
              ],
              result: "Filtering the original set by participant A returns one row."
            },
            {
              moves: [
                ["Base discrepancy set", "Filter by date independently", "Date view"]
              ],
              result: "Both independently filtered views return their expected row and preserve the input."
            }
          ],
          state: {
            "type": "FilteredRows",
            "participantRows": [
              "1"
            ],
            "dateRows": [
              "2"
            ],
            "sourceRows": [
              "1",
              "2"
            ]
          }
        }
      }
    })]
  },
  "function-composition": {
    experiments: [tracedExperiment({
      id: "function-composition",
      title: "Function composition",
      action: "Parse a padded 8,000-cent input and an empty input.",
      initial: {
        state: {
            "type": "RawAmount",
            "input": " 8000 "
          },
        result: "A padded 8,000-cent string and an empty string are ready."
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Padded input", "Trim to 8000", "Normalizer"]
              ],
              result: "Normalization trims the padded input to \"8000\" before the extra division."
            },
            {
              moves: [
                ["Normalizer", "Parse and divide by 100 again", "Incorrect 80-cent amount"]
              ],
              result: "An incorrect normalization changes 8,000 cents to 80 cents."
            }
          ],
          state: {
            "type": "ParsedAmount",
            "normalized": "8000",
            "amountCents": 80
          }
        },
        reference: {
          steps: [
            {
              moves: [
                ["Padded input", "Trim", "Normalizer"],
                ["Normalizer", "Parse integer cents", "Request converter"]
              ],
              result: "Trimming and parsing the padded input produces 8,000 cents."
            },
            {
              moves: [
                ["Request converter", "Preserve 8000 cents", "Payment request"],
                ["Empty input", "Format error", "Request converter"]
              ],
              result: "The padded amount remains 8,000 cents and the empty input is rejected."
            }
          ],
          state: {
            "type": "ParsedAmounts",
            "paddedAmountCents": 8000,
            "emptyInputError": "FormatException"
          }
        }
      }
    })]
  },
  "interpreter": {
    experiments: [tracedExperiment({
      id: "interpreter",
      title: "Interpreter",
      action: "Evaluate the same amount with and without explicit parentheses.",
      initial: {
        state: {
            "type": "RuleInput",
            "amountCents": 8000,
            "expressions": [
              "positive | <=9000 & <=10",
              "(positive | <=9000) & <=10"
            ]
          },
        result: "Two policy expressions and an 8,000-cent amount are ready."
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Expression and 8000", "Feed tokens", "Left-to-right evaluator"]
              ],
              result: "The ungrouped expression evaluates true for 8,000 cents under fixture precedence."
            },
            {
              moves: [
                ["Left-to-right evaluator", "Incorrect false for ungrouped rule", "Decision"]
              ],
              result: "Left-to-right evaluation loses the intended precedence."
            }
          ],
          state: {
            "type": "RuleDecision",
            "amountCents": 8000,
            "allowed": false
          }
        },
        reference: {
          steps: [
            {
              moves: [
                ["Rule text", "Parse grouping and precedence", "Expression tree"]
              ],
              result: "The grouped expression evaluates false for 8,000 cents."
            },
            {
              moves: [
                ["Expression tree", "Ungrouped true, grouped false", "Decision"]
              ],
              result: "The two grammar expressions return their distinct true and false results."
            }
          ],
          state: {
            "type": "RuleDecisions",
            "ungroupedAllowed": true,
            "groupedAllowed": false
          }
        }
      }
    })]
  },
  "monad": {
    experiments: [tracedExperiment({
      id: "monad",
      title: "Monad",
      action: "Resolve an unknown destination before attempting to debit.",
      initial: {
        state: {
            "type": "DestinationLookup",
            "key": "absent-key",
            "debitCalls": 0,
            "creditedAccounts": []
          },
        result: "An unresolved destination and debit operation are ready."
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Unknown key", "Substitute destination", "Default account"]
              ],
              result: "The missing key falls back to default-account and credits that account."
            },
            {
              moves: [
                ["Default account", "Use as though lookup succeeded", "Unintended credit"]
              ],
              result: "A default account receives an unintended credit."
            }
          ],
          state: {
            "type": "TransferResult",
            "credited": [
              "default-account"
            ],
            "debitCalls": 0
          }
        },
        reference: {
          steps: [
            {
              moves: [
                ["Unknown key", "Return unresolved destination", "Failed result"]
              ],
              result: "The unresolved-destination failure is present before Bind, with debit calls at zero."
            },
            {
              moves: [
                ["Failed result", "Skip debit continuation", "Debit function", "blocked"],
                ["Failed result", "Propagate original lookup error", "Caller"]
              ],
              result: "The destination error survives the chain and no debit is attempted."
            }
          ],
          state: {
            "type": "TransferResult",
            "error": "unresolved destination",
            "debitCalls": 0,
            "credited": []
          }
        }
      }
    })]
  },
  "notification": {
    experiments: [tracedExperiment({
      id: "notification",
      title: "Notification",
      action: "Submit an inactive request with a missing destination.",
      initial: {
        state: {
            "type": "PaymentRequest",
            "paymentId": "P1",
            "destination": "",
            "amountCents": 8000,
            "active": false,
            "walletAvailableCents": 10000
          },
        result: "An inactive payment with a missing destination is ready."
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Invalid request", "Reserve 8000 first", "Wallet"]
              ],
              result: "Reserving 8,000 before validation lowers wallet availability to 2,000 cents."
            },
            {
              moves: [
                ["Wallet", "2000 remains available", "Premature effect"],
                ["Validator", "Only destination problem returned", "Caller"]
              ],
              result: "Reservation occurs before validation and only the first error appears."
            }
          ],
          state: {
            "type": "ValidationResult",
            "firstError": "destination",
            "walletAvailableCents": 2000
          }
        },
        reference: {
          steps: [
            {
              moves: [
                ["Invalid request", "Collect destination and inactive issues", "Notification"]
              ],
              result: "Validation returns destination and inactive errors before reserve, leaving 10,000 cents available."
            },
            {
              moves: [
                ["Notification", "Return both issues", "Caller"],
                ["Notification", "Stop before reservation", "Wallet at 10000", "blocked"]
              ],
              result: "Both validation errors are shown and 10,000 cents remain available."
            }
          ],
          state: {
            "type": "ValidationResult",
            "errors": [
              "destination",
              "inactive"
            ],
            "walletAvailableCents": 10000
          }
        }
      }
    })]
  },
  "null-object": {
    experiments: [tracedExperiment({
      id: "null-object",
      title: "Null object",
      action: "Disable optional notification while the settlement outcome is unknown.",
      initial: {
        state: {
            "type": "Settlement",
            "paymentId": "P1",
            "availableCents": 10000,
            "amountCents": 8000,
            "outcome": "unknown"
          },
        result: "An 8,000-cent reservation and unknown outcome are ready."
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Reserve funds", "Place 8000 on hold", "Wallet"]
              ],
              result: "The fixture reserves 8,000 cents before applying a settlement answer."
            },
            {
              moves: [
                ["Fake confirmation", "Convert hold into a debit", "Wallet"]
              ],
              result: "A fake successful settlement consumes the 8,000-cent hold."
            }
          ],
          state: {
            "type": "WalletBalances",
            "availableCents": 2000,
            "heldCents": 0,
            "debitedCents": 8000
          }
        },
        reference: {
          steps: [
            {
              moves: [
                ["Reserve funds", "Place 8000 on hold", "Wallet"]
              ],
              result: "After reserve, NoNotice.Send leaves 8,000 cents held."
            },
            {
              moves: [
                ["NoNotice", "Skip optional notice", "Notification port"],
                ["Wallet", "Keep 8000 held", "Wallet observation"]
              ],
              result: "The neutral notifier has no effect on the hold."
            }
          ],
          state: {
            "type": "WalletBalances",
            "availableCents": 2000,
            "heldCents": 8000,
            "debitedCents": 0
          }
        }
      }
    })]
  },
  "rule-engine": {
    experiments: [tracedExperiment({
      id: "rule-engine",
      title: "Rule engine",
      action: "Recheck the same payment after switching from policy version 1 to version 2.",
      initial: {
        state: {
            "type": "VersionedPolicy",
            "paymentId": "P1",
            "amountCents": 8000,
            "limitsByVersion": {
              "1": 10000,
              "2": 5000
            }
          },
        result: "P1 is ready under policy versions 1 and 2."
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Current rule version 2", "Apply 5000 limit", "RuleBook"]
              ],
              result: "Version 2’s 5,000-cent limit rejects the 8,000-cent payment."
            },
            {
              moves: [
                ["RuleBook", "Retroactively reject 8000", "Incorrect historical explanation"]
              ],
              result: "Current rules give the old decision the wrong explanation."
            }
          ],
          state: {
            "type": "VersionedDecision",
            "policyVersion": 1,
            "replayVersion": 2,
            "allowed": false
          }
        },
        reference: {
          steps: [
            {
              moves: [
                ["Rule version 1", "Evaluate and record used version", "Versioned decision"]
              ],
              result: "Version 1’s 10,000-cent limit approves the payment and records version 1."
            },
            {
              moves: [
                ["Versioned decision", "Replay with version 1", "Original approval"],
                ["Current rule version 2", "Evaluate today's limit", "New rejection"]
              ],
              result: "Replay reproduces version 1's approval while version 2 rejects the same payment."
            }
          ],
          state: {
            "type": "VersionedDecision",
            "policyVersion": 1,
            "replayAllowed": true,
            "version2Allowed": false
          }
        }
      }
    })]
  },
  "special-case": {
    experiments: [tracedExperiment({
      id: "special-case",
      title: "Special case",
      action: "Drop the participant response after reserving 8,000 cents.",
      initial: {
        state: {
            "type": "Settlement",
            "paymentId": "P1",
            "availableCents": 10000,
            "amountCents": 8000,
            "outcome": "unknown"
          },
        result: "An 8,000-cent reservation is ready for an uncertain outcome."
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Missing response", "Substitute rejected answer", "Settlement handler"]
              ],
              result: "An explicit Unknown answer leaves 2,000 cents available after reserve."
            },
            {
              moves: [
                ["Settlement handler", "Release 8000 without confirmation", "Wallet"]
              ],
              result: "Defaulting the missing response to rejection releases the reservation."
            }
          ],
          state: {
            "type": "WalletBalances",
            "availableCents": 10000,
            "heldCents": 0
          }
        },
        reference: {
          steps: [
            {
              moves: [
                ["Missing response", "Represent unknown explicitly", "Settlement handler"]
              ],
              result: "The explicit Unknown answer keeps the 8,000-cent hold and leaves 2,000 available."
            },
            {
              moves: [
                ["Settlement handler", "Keep 8000 reserved", "Wallet"],
                ["Settlement handler", "Hand off unresolved outcome", "Reconciliation"]
              ],
              result: "An explicit unknown outcome keeps the hold and leaves 2,000 cents available."
            }
          ],
          state: {
            "type": "WalletBalances",
            "availableCents": 2000,
            "heldCents": 8000
          }
        }
      }
    })]
  },
  "specification": {
    experiments: [tracedExperiment({
      id: "specification",
      title: "Specification",
      action: "Validate the same request at the 8,000-cent boundary in both callers.",
      initial: {
        state: {
            "type": "PaymentRequest",
            "paymentId": "P1",
            "amountCents": 8000,
            "inclusiveLimitCents": 8000
          },
        result: "P1 at the 8,000-cent boundary is ready for both callers."
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Shared boundary values", "Evaluate copied strict less-than rule", "Duplicated predicate"]
              ],
              result: "The copied cents < 8000 predicate accepts 7,999 cents before the boundary."
            },
            {
              moves: [
                ["Duplicated predicate", "Reject 8000 incorrectly", "Boundary decision"]
              ],
              result: "A copied strict less-than check rejects the boundary."
            }
          ],
          state: {
            "type": "EligibilityDecision",
            "amountCents": 8000,
            "allowed": false
          }
        },
        reference: {
          steps: [
            {
              moves: [
                ["API", "Consult same criterion", "Eligibility specification"],
                ["Worker", "Consult same criterion", "Eligibility specification"]
              ],
              result: "The shared inclusive policy accepts 8,000 cents, unlike strict less-than."
            },
            {
              moves: [
                ["Eligibility specification", "Accept 7999 and 8000, reject 8001", "Boundary decision"]
              ],
              result: "The shared specification agrees with the expected inclusive boundary."
            }
          ],
          state: {
            "type": "CallerResults",
            "amountCents": 8000,
            "apiAllowed": true,
            "workerAllowed": true
          }
        }
      }
    })]
  },
  "strategy": {
    experiments: [tracedExperiment({
      id: "strategy",
      title: "Strategy",
      action: "Switch the decision policy from business day to holiday for the same payment.",
      initial: {
        state: {
            "type": "PaymentRequest",
            "paymentId": "P1",
            "amountCents": 8000,
            "profile": "holiday"
          },
        result: "P1 is ready for a holiday authorization decision."
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Holiday request", "Mobile uses ordinary limit", "Mobile decision"]
              ],
              result: "The older mobile handler does not recognize holiday and accepts 8,000 cents."
            },
            {
              moves: [
                ["Holiday request", "Portal uses holiday limit", "Portal decision"]
              ],
              result: "Channel-local policy logic disagrees for the holiday."
            }
          ],
          state: {
            "type": "AuthorizationDecision",
            "profile": "holiday",
            "mobileAllowed": true,
            "portalAllowed": false
          }
        },
        reference: {
          steps: [
            {
              moves: [
                ["LimitService", "Select daytime policy for business day", "Daytime strategy"],
                ["Daytime strategy", "Accept 8000", "Policy result"]
              ],
              result: "The business-day policy accepts P1 while the holiday policy with a 2,000-cent limit rejects it."
            },
            {
              moves: [
                ["LimitService", "Swap to 2000-cent holiday policy", "Holiday strategy"],
                ["Holiday strategy", "Reject 8000", "Policy result"]
              ],
              result: "Changing the policy changes the decision through the same input contract."
            }
          ],
          state: {
            "type": "AuthorizationDecision",
            "profile": "holiday",
            "allowed": false,
            "limitCents": 2000
          }
        }
      }
    })]
  },
  "template-method": {
    experiments: [tracedExperiment({
      id: "template-method",
      title: "Template method",
      action: "Import equivalent CSV and pipe records, then submit a malformed pipe record.",
      initial: {
        state: {
            "type": "ImportBatch",
            "csv": [
              "P,B,8"
            ],
            "pipe": [
              "P|B|8"
            ],
            "malformedPipe": [
              "P||0"
            ]
          },
        result: "Equivalent CSV and pipe records plus a malformed pipe record are ready."
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Malformed pipe row", "Parse P||0", "Unchecked pipe importer"]
              ],
              result: "The fixture’s unchecked parser imports P||0 with amount zero."
            },
            {
              moves: [
                ["Unchecked pipe importer", "Bypass shared validation", "Invalid zero-cent request"]
              ],
              result: "The unchecked variant imports a record with a zero amount."
            }
          ],
          state: {
            "type": "ImportedRequest",
            "paymentId": "P",
            "amountCents": 0
          }
        },
        reference: {
          steps: [
            {
              moves: [
                ["CSV parser", "Produce typed record", "Import workflow"],
                ["Pipe parser", "Produce equivalent record", "Import workflow"]
              ],
              result: "The valid CSV and pipe records produce equal Request values."
            },
            {
              moves: [
                ["Import workflow", "Validate every parsed row", "Shared validation"],
                ["Shared validation", "Reject malformed pipe row", "Format error"]
              ],
              result: "Both valid formats produce the same result and the malformed batch is rejected."
            }
          ],
          state: {
            "type": "ImportResult",
            "validFormatsEqual": true,
            "malformedError": "FormatException"
          }
        }
      }
    })]
  },
  "transaction-script": {
    experiments: [tracedExperiment({
      id: "transaction-script",
      title: "Transaction script",
      action: "Settle an 8,000-cent payment and request returns of 6,000 and 4,000 cents.",
      initial: {
        state: {
            "type": "Settlement",
            "account": "A",
            "paymentId": "P1",
            "balanceCents": 10000,
            "amountCents": 8000,
            "returnedCents": 0
          },
        result: "An 8,000-cent settlement and two return requests are ready."
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["First return for 6000", "Check amount alone", "Copied return script"]
              ],
              result: "The copied return script accepts 6,000 cents and records that return."
            },
            {
              moves: [
                ["Second return for 4000", "Also passes amount alone", "Copied return script"],
                ["Copied return script", "Refund total 10000 on 8000 payment", "Invalid return total"]
              ],
              result: "Separate return logic accepts 10,000 cents in total."
            }
          ],
          state: {
            "type": "ReturnResult",
            "acceptedReturnsCents": [
              6000,
              4000
            ],
            "totalReturnedCents": 10000
          }
        },
        reference: {
          steps: [
            {
              moves: [
                ["Settled P1", "Apply first return for 6000", "ReserveScript"]
              ],
              result: "After settlement, the script accepts the first return of 6,000 cents."
            },
            {
              moves: [
                ["Second return for 4000", "Combined amount exceeds 8000", "ReserveScript"],
                ["ReserveScript", "Refuse excessive cumulative return", "Caller"]
              ],
              result: "The first return succeeds and the second is rejected because cumulative returns would exceed the settlement."
            }
          ],
          state: {
            "type": "ReturnResult",
            "firstReturnAccepted": true,
            "secondReturnAccepted": false,
            "settledCents": 8000
          }
        }
      }
    })]
  }
};
