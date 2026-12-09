import {tracedExperiment} from '../simulation.js?v=9';

export const lessons = {
  'abstract-document': {
    experiments: [tracedExperiment({
      id: 'abstract-document',
      title: 'Abstract document',
      action: 'Read the original receipt and an extended receipt with a channel.',
      initial: {
        state: {type: 'ReceiptDocument', amountCents: 8000, properties: {}},
        result: 'Two receipt fixtures are ready.'
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Receipt amount", "Store text “8000”", "Untyped property bag"]
              ],
              result: 'The untyped amount is the string "8000".'
            },
            {
              moves: [
                ["Untyped property bag", "Cast string to Int64", "Cast error"]
              ],
              result: 'Reading the required amount from an untyped property raises a cast error.'
            }
          ],
          state: {type: 'UntypedReceipt', amount: '8000', error: 'InvalidCastException'}
        },
        reference: {
          steps: [
            {
              moves: [
                ["Original receipt", "Optional channel is absent", "Typed reader"]
              ],
              result: 'The original receipt has no channel, so Optional<string> returns null.'
            },
            {
              moves: [
                ["Extended receipt", "Channel is app, amount stays 8000 cents", "Typed reader"]
              ],
              result: 'The original receipt has no channel and the extended receipt returns app. The amount stays 8,000 cents.'
            }
          ],
          state: {type: 'ReceiptDocumentPair', original: {amountCents: 8000, channel: null}, extended: {amountCents: 8000, channel: 'app'}}
        }
      }
    })]
  },
  'abstract-factory': {
    experiments: [tracedExperiment({
      id: 'abstract-factory',
      title: 'Abstract factory',
      action: 'Submit the same instant payment key with matching and mismatched validator and initiator families.',
      initial: {
        state: {type: 'InstantPaymentKey', value: 'a@lab'},
        result: 'The same instant payment key is ready for both route families.'
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Payment key", "Accept a@lab", "Key validator"]
              ],
              result: 'The key family accepts a@lab.'
            },
            {
              moves: [
                ["Key validator", "Hand key to wrong family", "Account encoder"],
                ["Account encoder", "account:a@lab", "Wire payload"]
              ],
              result: 'A mismatched validator accepts the key and the initiator encodes it as an account.'
            }
          ],
          state: {type: 'RouteResult', key: 'a@lab', accepted: true, encoded: 'account:a@lab'}
        },
        reference: {
          steps: [
            {
              moves: [
                ["Key factory", "Create matching validator", "Key validator"],
                ["Key factory", "Create matching encoder", "Key encoder"],
                ["Key validator", "Pass a@lab", "Key encoder"]
              ],
              result: 'The matching family emits key:a@lab.'
            },
            {
              moves: [
                ["Key encoder", "key:a@lab", "Wire payload"],
                ["Account factory", "Reject key with account validator", "Route error"]
              ],
              result: 'The matching family encodes the key. The account family rejects the input.'
            }
          ],
          state: {type: 'RouteResults', keyRoute: 'key:a@lab', accountRouteError: 'FormatException'}
        }
      }
    })]
  },
  bridge: {
    experiments: [tracedExperiment({
      id: 'bridge',
      title: 'Bridge',
      action: 'Deliver the audit format through the app and email.',
      initial: {
        state: {type: 'Transfer', from: 'a', to: 'b', amountCents: 8000},
        result: 'An 8,000-cent transfer is ready for delivery.'
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Audit receipt", "App pair is defined", "App channel"]
              ],
              result: 'The coupled app formatter emits A>B:8000.'
            },
            {
              moves: [
                ["Audit receipt", "Email pair is missing", "Email error"]
              ],
              result: 'The coupled combinations cannot deliver audit through email.'
            }
          ],
          state: {type: 'CoupledDelivery', app: 'A>B:8000', emailError: 'NotSupportedException'}
        },
        reference: {
          steps: [
            {
              moves: [
                ["Transfer", "Format audit payload once", "Audit formatter"],
                ["Audit formatter", "A>B:8000", "App delivery"]
              ],
              result: 'The audit formatter emits A>B:8000.'
            },
            {
              moves: [
                ["Audit formatter", "Same audit payload", "Email delivery"]
              ],
              result: 'Both channels deliver the same audit payload through the new format.'
            }
          ],
          state: {type: 'ReceiptDelivery', app: 'A>B:8000', email: 'A>B:8000'}
        }
      }
    })]
  },
  builder: {
    experiments: [tracedExperiment({
      id: 'builder',
      title: 'Builder',
      action: 'Reuse one builder and add a note to the second payment.',
      initial: {
        state: {type: 'Transfer', from: 'a', to: 'b', amountCents: 8000, notes: []},
        result: 'One builder and an 8,000-cent transfer are ready.'
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["SharedNotesBuilder", "Append first", "Shared notes"],
                ["Shared notes", "Pass list by reference", "Receipt 1"]
              ],
              result: 'The first built payment contains [first].'
            },
            {
              moves: [
                ["SharedNotesBuilder", "Append second", "Shared notes"],
                ["Shared notes", "Receipt 1 now sees both", "Receipt 1"],
                ["Shared notes", "Same list instance", "Receipt 2"]
              ],
              result: 'The first payment gains a second note through a shared list.'
            }
          ],
          state: {type: 'SharedNotePayments', originalNotes: ['first', 'second'], nextNotes: ['first', 'second']}
        },
        reference: {
          steps: [
            {
              moves: [
                ["ReceiptBuilder", "Copy first note", "Receipt 1"]
              ],
              result: 'The first payment owns one note: [first].'
            },
            {
              moves: [
                ["ReceiptBuilder", "Copy first and second", "Receipt 2"],
                ["Receipt 1", "Still has only first", "Original snapshot"]
              ],
              result: 'The first payment keeps its single original note.'
            }
          ],
          state: {type: 'IndependentNotePayments', originalNotes: ['first'], nextNotes: ['first', 'second']}
        }
      }
    })]
  },
  component: {
    experiments: [tracedExperiment({
      id: 'component',
      title: 'Component',
      action: 'Advance the simulator clock and then send one payment.',
      initial: {
        state: {type: 'PaymentSimulation', clock: '1970-01-01T00:00:00Z', sentCount: 0, amountCents: 8000},
        result: 'The simulator is at Unix epoch; no payments were sent.'
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Advance virtual clock", "Also invokes transport", "Coupled tick"],
                ["Coupled tick", "Sends payment 1", "Transport"]
              ],
              result: 'The coupled tick advances the clock by 10 seconds and submits the 8,000-cent transfer.'
            },
            {
              moves: [
                ["Explicit submit", "Sends payment 2", "Transport"]
              ],
              result: 'The coupled clock sends an additional transfer.'
            }
          ],
          state: {type: 'PaymentSimulation', clock: '1970-01-01T00:00:20Z', sentCount: 2}
        },
        reference: {
          steps: [
            {
              moves: [
                ["Advance virtual clock", "Set time to +10 seconds", "Clock port"],
                ["Clock port", "Read current time only", "Payment simulator"]
              ],
              result: 'At 1970-01-01T00:00:10Z, Now has advanced and sent count is still 0.'
            },
            {
              moves: [
                ["Payment simulator", "Send one transfer at +10 seconds", "Transport"],
                ["Payment simulator", "Record instant", "Journal"]
              ],
              result: 'Advancing time sends nothing. The transfer records the new clock value.'
            }
          ],
          state: {type: 'PaymentSimulation', clock: '1970-01-01T00:00:10Z', sentCount: 1}
        }
      }
    })]
  },
  converter: {
    experiments: [tracedExperiment({
      id: 'converter',
      title: 'Converter',
      action: 'Round-trip 8,099 cents through the amount in BRL.',
      initial: {
        state: {type: 'Money', cents: 8099},
        result: 'Money contains 8,099 cents.'
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Integer amount", "Divide by 100", "Decimal BRL"]
              ],
              result: '8,099 cents converts to 80.99 BRL.'
            },
            {
              moves: [
                ["Decimal BRL", "Divide again and truncate", "80 cents returned"]
              ],
              result: 'An extra division changes the returned cent amount.'
            }
          ],
          state: {type: 'MoneyConversion', inputCents: 8099, reais: '80.99', returnedCents: 80}
        },
        reference: {
          steps: [
            {
              moves: [
                ["Integer amount", "8099 cents becomes R$80.99", "Decimal BRL"]
              ],
              result: '8,099 cents converts to 80.99 BRL.'
            },
            {
              moves: [
                ["Decimal BRL", "Multiply by 100 exactly", "8099 cents returned"]
              ],
              result: 'The conversion returns the original 8,099 cents.'
            }
          ],
          state: {type: 'MoneyConversion', inputCents: 8099, reais: '80.99', returnedCents: 8099}
        }
      }
    })]
  },
  'curiously-recurring-template-pattern': {
    experiments: [tracedExperiment({
      id: 'curiously-recurring-template-pattern',
      title: 'Curiously recurring template pattern',
      action: 'Apply the common amount step and then a key-specific builder step.',
      initial: {
        state: {type: 'KeyFixture', amountCents: null, key: null},
        result: 'A specialized key fixture is ready.'
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Key fixture", "Amount returns base type", "Untyped fixture"]
              ],
              result: 'The common step returns UntypedFixture and loses the specialized fixture type.'
            },
            {
              moves: [
                ["Untyped fixture", "Downcast to AccountFixture", "Invalid cast"]
              ],
              result: 'Casting the loosely typed result to a different specialized fixture fails.'
            }
          ],
          state: {type: 'UntypedFixture', amountCents: 123, castError: 'InvalidCastException'}
        },
        reference: {
          steps: [
            {
              moves: [
                ["KeyFixture", "Amount returns KeyFixture", "Specialized fixture"]
              ],
              result: 'The specialized amount step returns KeyFixture with 123 cents.'
            },
            {
              moves: [
                ["Specialized fixture", "Set a@lab and keep 123 cents", "Key draft"]
              ],
              result: 'The specialized builder retains the amount and its key-specific operation.'
            }
          ],
          state: {type: 'KeyFixture', amountCents: 123, key: 'a@lab'}
        }
      }
    })]
  },
  'extension-objects': {
    experiments: [tracedExperiment({
      id: 'extension-objects',
      title: 'Extension objects',
      action: 'Look up the same receipt through adapters with and without the optional capability.',
      initial: {
        state: {type: 'ReceiptLookupAdapters', receiptId: 'P1', optionalLookup: true},
        result: 'Receipt P1 and two adapters are ready.'
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Receipt request", "Assume lookup exists", "Basic adapter"]
              ],
              result: 'The adapter throws NotSupportedException when asked for receipt P1.'
            },
            {
              moves: [
                ["Basic adapter", "Throw unsupported operation", "Caller"]
              ],
              result: 'Calling an unsupported lookup throws.'
            }
          ],
          state: {type: 'UnsupportedLookupResult', receiptId: 'P1', error: 'NotSupportedException'}
        },
        reference: {
          steps: [
            {
              moves: [
                ["Receipt request", "Find IReceiptLookup, returns null", "Basic adapter"]
              ],
              result: 'The adapter without IReceiptLookup returns null.'
            },
            {
              moves: [
                ["Receipt request", "Discover IReceiptLookup", "Extended adapter"],
                ["Extended adapter", "Return P1 receipt", "Caller"]
              ],
              result: 'The unsupported adapter exposes no lookup extension. The capable adapter returns the receipt.'
            }
          ],
          state: {type: 'OptionalLookupResult', receiptId: 'P1', unsupported: null, supported: 'receipt:P1'}
        }
      }
    })]
  },
  factory: {
    experiments: [tracedExperiment({
      id: 'factory',
      title: 'Factory',
      action: 'Select an unknown initiation mode and request a route.',
      initial: {
        state: {type: 'RouteRequest', mode: 'invented', value: '123'},
        result: 'Unknown mode invented is ready for route selection.'
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Unknown mode", "Fall through to default", "Mode selector"]
              ],
              result: 'The catch-all selector creates AccountRoute.'
            },
            {
              moves: [
                ["Mode selector", "Create AccountRoute", "Route request"],
                ["Route request", "Treat input as account", "Encoded account"]
              ],
              result: 'The default route treats the unknown mode as an account.'
            }
          ],
          state: {type: 'AccountRoute', mode: 'invented', result: 'account:123'}
        },
        reference: {
          steps: [
            {
              moves: [
                ["Unknown mode", "Check registered modes", "Route factory"]
              ],
              result: 'The route factory checks the unrecognized mode.'
            },
            {
              moves: [
                ["Route factory", "Reject unsupported mode", "Caller"]
              ],
              result: 'The route factory rejects the unknown mode.'
            }
          ],
          state: {type: 'RouteFactoryResult', mode: 'invented', error: 'ArgumentException'}
        }
      }
    })]
  },
  'factory-kit': {
    experiments: [tracedExperiment({
      id: 'factory-kit',
      title: 'Factory kit',
      action: 'Start a profile with the required account adapter missing and attempt a reservation.',
      initial: {
        state: {type: 'RouteProfile', registered: ['key'], required: ['key', 'account'], availableCents: 10000},
        result: 'The key-only profile and 10,000-cent account are ready.'
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Payment request", "Reserve 8000 cents first", "Wallet"]
              ],
              result: 'The account reserves 8,000 cents, leaving 2,000 available.'
            },
            {
              moves: [
                ["Wallet", "Balance already reduced", "Failed operation"],
                ["Unchecked registry", "Account adapter missing", "Failed operation"]
              ],
              result: 'The missing registration is found after the reservation leaves 2,000 cents available.'
            }
          ],
          state: {type: 'InvalidRouteProfile', missing: 'account', reservedCents: 8000, availableCents: 2000, error: 'KeyNotFoundException'}
        },
        reference: {
          steps: [
            {
              moves: [
                ["Profile", "Validate key and account factories", "RouteKit"]
              ],
              result: 'Startup finds that the required account adapter is missing.'
            },
            {
              moves: [
                ["RouteKit", "Stop on missing account factory", "Startup failure"],
                ["RouteKit", "Wallet is never called", "Wallet remains at 10000 cents", "blocked"]
              ],
              result: 'The profile fails validation before a reservation.'
            }
          ],
          state: {type: 'ValidatedRouteProfile', missing: 'account', reservedCents: 0, availableCents: 10000, error: 'ArgumentException'}
        }
      }
    })]
  },
  'factory-method': {
    experiments: [tracedExperiment({
      id: 'factory-method',
      title: 'Factory method',
      action: 'Add a receipt formatter and call both creators through their shared interface.',
      initial: {
        state: {type: 'Transfer', from: 'a', to: 'b', amountCents: 8000},
        result: 'An 8,000-cent transfer and two issuers are ready.'
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Shared issue call", "Choose hard-coded app/audit case", "Central formatter"]
              ],
              result: 'The hard-coded app and audit pair emits A>B:8000.'
            },
            {
              moves: [
                ["Central formatter", "New combination unavailable", "Format error"]
              ],
              result: 'A hard-coded channel cannot select the new format.'
            }
          ],
          state: {type: 'CoupledReceiptFormat', app: 'A>B:8000', emailError: 'NotSupportedException'}
        },
        reference: {
          steps: [
            {
              moves: [
                ["Compact issuer", "Factory method selects compact format", "Compact formatter"],
                ["Compact formatter", "B;8000", "Receipt output"]
              ],
              result: 'The compact creator returns B;8000 through the shared interface.'
            },
            {
              moves: [
                ["Audit issuer", "Same issue workflow selects audit format", "Audit formatter"],
                ["Audit formatter", "A>B:8000", "Receipt output"]
              ],
              result: 'The compact and existing creators return their respective formats through the same call.'
            }
          ],
          state: {type: 'IssuerResults', compact: 'B;8000', audit: 'A>B:8000'}
        }
      }
    })]
  },
  'fluent-interface': {
    experiments: [tracedExperiment({
      id: 'fluent-interface',
      title: 'Fluent interface',
      action: 'Build a transfer with the amount missing and then supply 8,000 cents.',
      initial: {
        state: {type: 'FluentPayment', from: 'a', to: 'b', amountCents: null},
        result: 'The draft has payer a, recipient b, and no amount.'
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Partial draft", "From and To without Pay", "Loose builder"]
              ],
              result: 'The omitted optional amount defaults to zero cents.'
            },
            {
              moves: [
                ["Loose builder", "Build silently supplies zero", "Incorrect transfer"]
              ],
              result: 'The incomplete transfer silently receives a zero amount.'
            }
          ],
          state: {type: 'Transfer', from: 'a', to: 'b', amountCents: 0}
        },
        reference: {
          steps: [
            {
              moves: [
                ["Partial draft", "Build checks required fields", "FluentPayment"],
                ["FluentPayment", "Missing amount error", "Caller"]
              ],
              result: 'InvalidOperationException reports that the amount is missing.'
            },
            {
              moves: [
                ["Caller", "Pay 8000 cents and build", "FluentPayment"],
                ["FluentPayment", "Fully specified transfer", "Complete transfer"]
              ],
              result: 'Build reports the missing amount. With the amount supplied it produces the intended transfer.'
            }
          ],
          state: {type: 'Transfer', from: 'a', to: 'b', amountCents: 8000}
        }
      }
    })]
  },
  immutable: {
    experiments: [tracedExperiment({
      id: 'immutable',
      title: 'Immutable',
      action: 'Change the amount seen by a second reader.',
      initial: {
        state: {type: 'Transfer', from: 'a', to: 'b', amountCents: 8000},
        result: 'The original transfer contains 8,000 cents.'
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Second reader", "Change shared amount to 300", "Live transfer"]
              ],
              result: 'The shared live amount object changes to 300 cents.'
            },
            {
              moves: [
                ["Live transfer", "Original reference now reads 300", "First reader"]
              ],
              result: 'The existing reader sees the mutation through the same object.'
            }
          ],
          state: {type: 'SharedMutableAmount', originalCents: 300, readerCents: 300}
        },
        reference: {
          steps: [
            {
              moves: [
                ["Transfer at 8000 cents", "Copy with new amount", "Snapshot at 300 cents"]
              ],
              result: 'A new transfer snapshot contains 300 cents.'
            },
            {
              moves: [
                ["Transfer at 8000 cents", "Original value preserved", "First reader"],
                ["Snapshot at 300 cents", "Return new value", "Second reader"]
              ],
              result: 'The new snapshot has 300 cents and the original retains 8,000.'
            }
          ],
          state: {type: 'TransferSnapshots', originalCents: 8000, updatedCents: 300}
        }
      }
    })]
  },
  money: {
    experiments: [tracedExperiment({
      id: 'money',
      title: 'Money',
      action: 'Add ten one-cent values and try an amount with a third decimal place.',
      initial: {
        state: {type: 'Money', totalCents: 0, additions: 10},
        result: 'The exact total starts at 0 cents.'
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Ten one-cent inputs", "Add using binary floating point", "Approximate sum"]
              ],
              result: 'Binary floating-point approximation differs from exact 0.10 BRL.'
            },
            {
              moves: [
                ["Approximate sum", "Compare with 0.10", "Equality fails"]
              ],
              result: 'Binary floating-point addition differs from exact 0.10 BRL.'
            }
          ],
          state: {type: 'FloatingPointComparison', approximate: 0.09999999999999999, exactCents: 10, invalidInput: '0.001'}
        },
        reference: {
          steps: [
            {
              moves: [
                ["Ten one-cent inputs", "Add integers", "Money in cents"],
                ["Money in cents", "Ten cents exactly", "R$0.10"]
              ],
              result: 'Each addition accumulates one exact cent.'
            },
            {
              moves: [
                ["R$0.001", "Reject third decimal place", "Money validation"]
              ],
              result: 'The total is exactly 0.10 BRL and the third decimal place is rejected.'
            }
          ],
          state: {type: 'ExactMoney', totalCents: 10, totalReais: '0.10', invalidInput: '0.001', error: 'ArgumentOutOfRangeException'}
        }
      }
    })]
  },
  'parameter-object': {
    experiments: [tracedExperiment({
      id: 'parameter-object',
      title: 'Parameter object',
      action: 'Swap the payer and recipient arguments for an 8,000-cent debit.',
      initial: {
        state: {type: 'TransferIntent', payerId: 'A', recipientId: 'B', amountCents: 8000},
        result: 'Payer A, recipient B, and an 8,000-cent debit are ready.'
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Recipient B", "Passed in payer position", "Three-string call"],
                ["Payer A", "Passed in recipient position", "Three-string call"]
              ],
              result: 'The string API accepts recipient B in the payer position.'
            },
            {
              moves: [
                ["Three-string call", "Debit 8000 cents from B", "Wrong account"]
              ],
              result: 'Interchangeable strings debit the intended recipient.'
            }
          ],
          state: {type: 'LegacyDebit', payerId: 'B', recipientId: 'A', amountCents: 8000, result: 'B:8000'}
        },
        reference: {
          steps: [
            {
              moves: [
                ["Payer A", "From role", "Typed transfer"],
                ["Recipient B", "To role", "Typed transfer"],
                ["8000 cents", "Amount", "Typed transfer"]
              ],
              result: 'The typed transfer keeps From A and To B at 8,000 cents.'
            },
            {
              moves: [
                ["Typed transfer", "Debit A", "Correct account"],
                ["Swapped role arguments", "Compile-time type mismatch", "C# compiler"]
              ],
              result: 'Named, role-specific values keep the payer identity and a reversed typed call fails compilation.'
            }
          ],
          state: {type: 'Transfer', payerId: 'A', recipientId: 'B', amountCents: 8000, reversedCallError: 'CS1503'}
        }
      }
    })]
  },
  'private-class-data': {
    experiments: [tracedExperiment({
      id: 'private-class-data',
      title: 'Private class data',
      action: 'Try to reserve above the available amount and then mutate the reservation outside the domain.',
      initial: {
        state: {type: 'Reservation', balanceCents: 100, availableCents: 100},
        result: 'The reservation account has 100 cents available.'
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Reserve 80 cents", "Record hold", "Exposed amount"]
              ],
              result: 'A reservation of 80 cents is exposed.'
            },
            {
              moves: [
                ["Public setter", "Write negative hold", "Exposed amount"],
                ["Exposed amount", "Invalid 180 available", "Wallet reader"]
              ],
              result: 'A public setter permits an invalid reservation and makes the balance exceed its starting amount.'
            }
          ],
          state: {type: 'MutableReservation', balanceCents: 100, reservedCents: -80, availableCents: 180}
        },
        reference: {
          steps: [
            {
              moves: [
                ["Reserve 80 cents", "Validate and adjust private hold", "Reservation"]
              ],
              result: 'The domain reserves 80 cents and leaves 20 cents available.'
            },
            {
              moves: [
                ["Reserve another 21 cents", "Reject with only 20 available", "Reservation"],
                ["Reservation", "Available stays 20", "Wallet reader"]
              ],
              result: 'The domain operation rejects the invalid request and preserves the available balance.'
            }
          ],
          state: {type: 'Reservation', balanceCents: 100, reservedCents: 80, availableCents: 20, error: 'ArgumentOutOfRangeException'}
        }
      }
    })]
  },
  property: {
    experiments: [tracedExperiment({
      id: 'property',
      title: 'Property',
      action: 'Read the optional channel with the correct key, a misspelled name, and the wrong type.',
      initial: {
        state: {type: 'ReceiptProperties', entries: {}, channelKey: 'PropertyKey<string>(channel)'},
        result: 'A typed channel key and empty receipt properties are ready.'
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Untyped dictionary", "Store Boolean under cents", "Open property"]
              ],
              result: 'An open dictionary stores Boolean true under the cents key.'
            },
            {
              moves: [
                ["Open property", "Read as integer", "Invalid cast"]
              ],
              result: 'An open dictionary can store the required amount under an unusable type.'
            }
          ],
          state: {type: 'UntypedProperties', cents: true, amountError: 'InvalidCastException'}
        },
        reference: {
          steps: [
            {
              moves: [
                ["Channel key of type string", "Read channel", "ReceiptProperties"],
                ["ReceiptProperties", "Return app", "Caller"]
              ],
              result: 'The typed key returns app.'
            },
            {
              moves: [
                ["Wrong name or value type", "Fail key contract", "ReceiptProperties"],
                ["ReceiptProperties", "Reject invalid access", "Caller"]
              ],
              result: 'The channel reads as app with its typed key. Invalid names and types are rejected.'
            }
          ],
          state: {type: 'ReceiptProperties', channel: 'app', misspelledError: 'KeyNotFoundException', wrongTypeError: 'FormatException'}
        }
      }
    })]
  },
  prototype: {
    experiments: [tracedExperiment({
      id: 'prototype',
      title: 'Prototype',
      action: 'Clone a draft to a different recipient and edit the clone\'s notes.',
      initial: {
        state: {type: 'Draft', destination: 'B', notes: ['original']},
        result: 'Draft for B has one original note.'
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Original draft", "Copy object with same note list", "Shallow clone"]
              ],
              result: 'The copied draft still points at the original notes list.'
            },
            {
              moves: [
                ["Shallow clone", "Clear shared notes", "Shared list"],
                ["Shared list", "Original loses its note", "Original draft"]
              ],
              result: 'The shallow clone shares the list and clearing it also clears the original notes.'
            }
          ],
          state: {type: 'ShallowDrafts', originalDestination: 'B', cloneDestination: 'C', originalNotes: [], cloneNotes: []}
        },
        reference: {
          steps: [
            {
              moves: [
                ["Original draft", "Copy notes and change destination to C", "Independent clone"]
              ],
              result: 'The copied draft targets C and owns a separate notes list.'
            },
            {
              moves: [
                ["Independent clone", "Append to its own list", "Clone notes"],
                ["Original draft", "Original note unchanged", "Original notes"]
              ],
              result: 'The clone owns its notes and leaves the original note intact.'
            }
          ],
          state: {type: 'IndependentDrafts', originalDestination: 'B', cloneDestination: 'C', originalNotes: ['original'], cloneNotes: ['original', 'next']}
        }
      }
    })]
  },
  'role-object': {
    experiments: [tracedExperiment({
      id: 'role-object',
      title: 'Role object',
      action: 'Use the same participant as payer and receiver in successive transfers.',
      initial: {
        state: {type: 'Participant', id: 'PSP1', transferCount: 0},
        result: 'Participant PSP1 is ready for both roles.'
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Existing registration", "Payer role", "PSP1"]
              ],
              result: 'The second registration creates a new participant identity.'
            },
            {
              moves: [
                ["New registration", "Receiver role has different identity", "Second participant"]
              ],
              result: 'Creating another participant for the receiver introduces a second identity.'
            }
          ],
          state: {type: 'ParticipantRoles', payerId: 'PSP1', receiverId: 'PSP2', sameIdentity: false}
        },
        reference: {
          steps: [
            {
              moves: [
                ["Payer role", "Wraps PSP1", "Shared participant"]
              ],
              result: 'The payer role wraps Participant PSP1.'
            },
            {
              moves: [
                ["Receiver role", "Wraps the same PSP1", "Shared participant"]
              ],
              result: 'Both roles refer to the same participant.'
            }
          ],
          state: {type: 'ParticipantRoles', payerId: 'PSP1', receiverId: 'PSP1', sameIdentity: true}
        }
      }
    })]
  },
  'step-builder': {
    experiments: [tracedExperiment({
      id: 'step-builder',
      title: 'Step builder',
      action: 'Try to build a transfer before supplying a destination.',
      initial: {
        state: {type: 'TransferDraft', source: 'a', destination: null, amountCents: 8000},
        result: 'Payer a, no destination, and 8,000 cents are ready.'
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Draft with payer and amount", "Build without validation", "Unrestricted builder"]
              ],
              result: 'The unrestricted draft has no destination.'
            },
            {
              moves: [
                ["Unrestricted builder", "Emits missing destination", "Invalid transfer"]
              ],
              result: 'The unrestricted builder emits a draft with no destination.'
            }
          ],
          state: {type: 'UnsafeDraftResult', source: 'a', destination: null, amountCents: 8000}
        },
        reference: {
          steps: [
            {
              moves: [
                ["Payer stage", "Exposes To only", "Destination stage"],
                ["Call Pay before To", "CS1061", "C# compiler"]
              ],
              result: 'Compiler reports CS1061: Pay is unavailable before To.'
            },
            {
              moves: [
                ["Destination stage", "To enables Pay", "Amount stage"],
                ["Amount stage", "Pay completes transfer", "Valid transfer"]
              ],
              result: 'The incomplete call is rejected at compile time and the full sequence produces the transfer.'
            }
          ],
          state: {type: 'Transfer', source: 'a', destination: 'b', amountCents: 8000, incompleteCallError: 'CS1061'}
        }
      }
    })]
  },
  'type-object': {
    experiments: [tracedExperiment({
      id: 'type-object',
      title: 'Type object',
      action: 'Apply the same amount to the registered app and kiosk channels.',
      initial: {
        state: {type: 'Money', amountCents: 8000, channels: ['app', 'kiosk']},
        result: 'An 8,000-cent amount and registered app/kiosk channels are ready.'
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["Conflicting channel flags", "Resolve both as app", "Boolean selector"]
              ],
              result: 'Both flags select the app limit of 9,000 cents.'
            },
            {
              moves: [
                ["Boolean selector", "Apply unintended 9000 limit", "8000-cent payment accepted"]
              ],
              result: 'Conflicting Boolean flags can accept the amount under an unintended policy.'
            }
          ],
          state: {type: 'BooleanFlags', app: true, kiosk: true, selectedLimitCents: 9000, accepted: true}
        },
        reference: {
          steps: [
            {
              moves: [
                ["App type", "Apply 9000 limit", "App accepts 8000"]
              ],
              result: 'The registered app limit is 9,000 cents, so the amount is accepted.'
            },
            {
              moves: [
                ["Kiosk type", "Apply 2000 limit", "Kiosk rejects 8000"]
              ],
              result: 'The app accepts the amount and the kiosk rejects it through their registered types.'
            }
          ],
          state: {type: 'ChannelTypes', appLimitCents: 9000, appAccepted: true, kioskLimitCents: 2000, kioskAccepted: false}
        }
      }
    })]
  },
  'value-object': {
    experiments: [tracedExperiment({
      id: 'value-object',
      title: 'Value object',
      action: 'Deduplicate two differently cased and spaced forms of the same account.',
      initial: {
        state: {type: 'AccountInputs', values: [' account-a ', 'ACCOUNT-A']},
        result: 'Two account inputs refer to the same normalized identity.'
      },
      branches: {
        counterexample: {
          steps: [
            {
              moves: [
                ["First account object", "Compare by instance", "Reference set"]
              ],
              result: 'The first account keeps its own object reference.'
            },
            {
              moves: [
                ["Second account object", "Different pointer, add again", "Reference set"]
              ],
              result: 'Reference equality retains two account objects.'
            }
          ],
          state: {type: 'ReferenceAccounts', inputs: [' account-a ', 'ACCOUNT-A'], uniqueCount: 2}
        },
        reference: {
          steps: [
            {
              moves: [
                ["Spaced and mixed-case labels", "Trim and normalize", "AccountRef"]
              ],
              result: 'Whitespace is trimmed and casing is normalized.'
            },
            {
              moves: [
                ["AccountRef", "Equal canonical values", "One set entry"]
              ],
              result: 'Normalization and value equality produce one account.'
            }
          ],
          state: {type: 'AccountRefValues', normalized: ['ACCOUNT-A', 'ACCOUNT-A'], uniqueCount: 1}
        }
      }
    })]
  }
};
