import {tracedExperiment} from '../simulation.js?v=9';

// All traces use synthetic portal fixtures; none performs real API, authentication, or preference writes.
const entries = [
  {
    id: 'backends-for-frontends',
    title: 'Share authoritative payment status across portal views',
    action: 'Read the same pending payment in payer and operations views.',
    initial: {
      state: {type: 'PortalPayment', paymentId: 'p1', status: 'accepted', cents: 8000, revision: 1},
      result: 'Synthetic fixture: payment p1 is accepted at revision 1 with 8,000 cents.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Authoritative model", "Accepted", "Payer backend"]
            ],
            result: 'The payer view reads the authoritative accepted status for p1.'
          },
          {
            moves: [
              ["Operations backend", "Recompute settled from positive cents", "Operator view"]
            ],
            result: "Recomputing settlement in one backend makes the two views disagree."
          }
        ],
        state: {type: 'PortalViews', payerStatus: 'accepted', operationsStatus: 'settled', revision: 1}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Shared payment model", "Project accepted and payer fields", "Payer backend"]
            ],
            result: 'The payer view receives accepted from the shared payment model.'
          },
          {
            moves: [
              ["Shared payment model", "Same accepted plus revision", "Operations backend"]
            ],
            result: "Both views retain the same payment status with audience-specific fields."
          }
        ],
        state: {type: 'PortalViews', payerStatus: 'accepted', operationsStatus: 'accepted', revision: 1, audienceFields: ['payerSummary', 'reconciliationRevision']}
      }
    }
  },
  {
    id: 'bloc',
    title: 'Keep one identity for an in-flight screen intent',
    action: 'Submit twice while the same screen intent is in flight, then complete and resubmit.',
    initial: {
      state: {type: 'SubmitIntent', intent: 'payment-p1', status: 'in-flight', generatedIds: []},
      result: 'Synthetic fixture: payment-p1 is in flight and has not yet been confirmed.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["First tap", "Create attempt 1", "Unchecked click handler"]
            ],
            result: 'The first tap generates identity attempt-1 for payment-p1.'
          },
          {
            moves: [
              ["Second tap", "Independently create attempt 2", "Unchecked click handler"]
            ],
            result: "An unchecked handler generates a different identity on each click."
          }
        ],
        state: {type: 'SubmitResult', inFlightIds: ['attempt-1', 'attempt-2'], effects: 2, confirmed: false}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Submit twice", "Reuse stored attempt 1 while in flight", "SubmitBloc"]
            ],
            result: 'Both taps during the in-flight intent return identity attempt-1.'
          },
          {
            moves: [
              ["Matching finish event", "Clear in-flight identity", "SubmitBloc"],
              ["SubmitBloc", "Subsequent submit creates new intent", "Next payment attempt"]
            ],
            result: "The in-flight taps reuse the same identity. A later intent receives a new one."
          }
        ],
        state: {type: 'SubmitResult', inFlightIds: ['attempt-1', 'attempt-1'], nextIntentId: 'attempt-2', effects: 1, confirmed: true}
      }
    }
  },
  {
    id: 'client-session',
    title: 'Revalidate a restored draft against current funds',
    action: 'Restore a saved 8,000-cent draft after available funds fall to 2,000 cents.',
    initial: {
      state: {type: 'BrowserDraft', paymentId: 'p', amountCents: 8000, savedBalanceCents: 10000, currentBalanceCents: 2000},
      result: 'Synthetic fixture: the saved 8,000-cent draft predates the current 2,000-cent balance.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Browser", "Restore saved 8000-cent draft", "Client session"]
            ],
            result: 'The browser restores payment p with its saved amount of 8,000 cents.'
          },
          {
            moves: [
              ["Client session", "Trust saved amount without consulting funds", "Incorrect acceptance"]
            ],
            result: "Trusting browser-supplied values accepts the draft without checking current funds."
          }
        ],
        state: {type: 'DraftResult', accepted: true, amountCents: 8000, availableCents: 2000, serverValidated: false}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Client session", "Send restored draft", "Server validation"]
            ],
            result: 'The server receives the restored payment p draft for 8,000 cents.'
          },
          {
            moves: [
              ["Wallet", "Supply current 2000 cents", "Server validation"],
              ["Server validation", "Decline insufficient balance", "Caller"]
            ],
            result: "The server revalidates the draft and rejects it at the lower balance."
          }
        ],
        state: {type: 'DraftResult', accepted: false, amountCents: 8000, availableCents: 2000, serverValidated: true}
      }
    }
  },
  {
    id: 'composite-view',
    title: 'Keep a receipt visible when its timeline fails',
    action: 'Render a settled payment while its timeline section is unavailable.',
    initial: {
      state: {type: 'ReceiptSections', paymentId: 'p1', receiptStatus: 'settled', timeline: 'offline'},
      result: 'Synthetic fixture: payment p1 is settled and its timeline section is offline.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Receipt and timeline", "Render as one operation", "Coupled card builder"]
            ],
            result: 'The receipt section can return settled while the timeline throws IOException.'
          },
          {
            moves: [
              ["Timeline failure", "Abort whole card", "Hidden receipt"]
            ],
            result: "Throwing from a secondary section hides the whole receipt."
          }
        ],
        state: {type: 'ReceiptResult', rendered: false, receiptStatus: null, timelineStatus: 'error'}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Receipt section", "Render settled", "Composite view"],
              ["Timeline section", "Report unavailable", "Composite view"]
            ],
            result: 'The receipt section returns settled and the timeline section reports no value.'
          },
          {
            moves: [
              ["Composite view", "Show successful section and mark timeline missing", "Reader"]
            ],
            result: "The settlement remains visible and the unavailable section is marked."
          }
        ],
        state: {type: 'ReceiptResult', rendered: true, receiptStatus: 'settled', timelineStatus: 'unavailable'}
      }
    }
  },
  {
    id: 'flux',
    title: 'Replay dashboard actions through one store',
    action: 'Replay saved dashboard actions that include a late response.',
    initial: {
      state: {type: 'ActionStore', paymentId: 'p1', status: 'pending', actions: []},
      result: 'Synthetic fixture: the p1 store is pending before settlement and a late response arrive.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Arrivals: settled then old accepted", "Send through store", "Action log"]
            ],
            result: 'The store records settled followed by the older pending response.'
          },
          {
            moves: [
              ["Private view update", "Apply last arrival directly", "Stale component state"]
            ],
            result: "A direct private mutation makes one view disagree with the store."
          }
        ],
        state: {type: 'ReplayResult', storeStatus: 'settled', panelStatus: 'pending', replayStatus: 'pending'}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Arrivals: settled then old accepted", "Dispatch and record both", "Live store"]
            ],
            result: 'The saved action sequence contains settled followed by the late pending response.'
          },
          {
            moves: [
              ["Action log", "Replay through version rule", "Replay store"],
              ["Replay store", "Same settled result", "View"]
            ],
            result: "Replay reaches the same settled state as the live store."
          }
        ],
        state: {type: 'ReplayResult', storeStatus: 'settled', panelStatus: 'settled', replayStatus: 'settled'}
      }
    }
  },
  {
    id: 'front-controller',
    title: 'Dispatch known and unknown portal routes explicitly',
    action: 'Request the known payment route and an unknown route.',
    initial: {
      state: {type: 'PortalRoutes', registered: ['/instant-payments'], knownPaymentId: 'p', queryCount: 0},
      result: 'Synthetic fixture: /instant-payments is registered for payment p and /other is not mapped.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Known path", "Route to payment", "Catch-all controller"]
            ],
            result: 'The known /instant-payments request reaches payment p.'
          },
          {
            moves: [
              ["Unknown path", "Return success by default", "Incorrect 200"]
            ],
            result: "Catch-all dispatch returns success for the unknown path."
          }
        ],
        state: {type: 'RouteResult', knownStatus: 200, unknownStatus: 200, unknownBody: 'ok', queryCount: 1}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Known path", "Dispatch registered route once", "Front controller"],
              ["Front controller", "Call payment handler", "Payment query"]
            ],
            result: 'The registered /instant-payments route queries payment p once and returns 200.'
          },
          {
            moves: [
              ["Unknown path", "Return 404 with no handler", "Front controller"]
            ],
            result: "The known route performs one query and the unknown route returns a not-found result."
          }
        ],
        state: {type: 'RouteResult', knownStatus: 200, unknownStatus: 404, unknownBody: 'not-found', queryCount: 1}
      }
    }
  },
  {
    id: 'intercepting-filter',
    title: 'Mask request keys before logging failures',
    action: 'Throw a request error after applying correlation and masking.',
    initial: {
      state: {type: 'PortalRequest', correlationId: 'c1', key: 'synthetic-key', handler: 'throws'},
      result: 'Synthetic fixture: request c1 carries a synthetic key and its handler will fail.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Request c1", "Log unmasked synthetic key first", "Log filter"]
            ],
            result: 'The logging filter sees c1 and the unmasked synthetic key.'
          },
          {
            moves: [
              ["Log filter", "Log already contains key", "Log sink"],
              ["Log filter", "Mask too late", "Request handler"]
            ],
            result: "Logging before masking records the synthetic key."
          }
        ],
        state: {type: 'FilterResult', error: 'IOException', logEntry: 'c1/synthetic-key', keyMasked: false}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Request c1", "Mask key before forwarding", "Mask filter"],
              ["Mask filter", "Send correlation and redacted key", "Log filter"]
            ],
            result: 'The masking filter changes the key to *** and preserves correlation c1.'
          },
          {
            moves: [
              ["Failing handler", "Propagate same exception", "Caller"],
              ["Log filter", "Log c1 and asterisks only", "Log sink"]
            ],
            result: "The error log keeps correlation and masks the key."
          }
        ],
        state: {type: 'FilterResult', error: 'IOException', logEntry: 'c1/***', keyMasked: true}
      }
    }
  },
  {
    id: 'microservices-aggregrator',
    title: 'Keep payment status separate from notification availability',
    action: 'Fetch a settled payment while the notification component is unavailable.',
    initial: {
      state: {type: 'PortalBundle', paymentId: 'p1', paymentStatus: 'settled', notice: 'offline'},
      result: 'Synthetic fixture: payment p1 is settled while its notification component is offline.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Payment source", "Settled", "Unchecked aggregator"],
              ["Notice source", "Unavailable", "Unchecked aggregator"]
            ],
            result: 'The payment component returns settled and the notice component throws IOException.'
          },
          {
            moves: [
              ["Unchecked aggregator", "Reclassify payment using notice failure", "Incorrect rejected status"]
            ],
            result: "Treating missing notification as rejection changes the payment status."
          }
        ],
        state: {type: 'BundleResult', paymentStatus: 'rejected', noticeStatus: 'error'}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Payment source", "Authoritative settled value", "Aggregator"]
            ],
            result: 'The payment component returns settled independently of the failed notice.'
          },
          {
            moves: [
              ["Notice source", "Report notice unavailable", "Aggregator"],
              ["Aggregator", "Keep settled with missing notice", "Response bundle"]
            ],
            result: "The bundle retains settled payment and explicitly marks the notice unavailable."
          }
        ],
        state: {type: 'BundleResult', paymentStatus: 'settled', noticeStatus: 'unavailable'}
      }
    }
  },
  {
    id: 'microservices-client-side-ui-composition',
    title: 'Mount the statement while a neighboring support panel fails',
    action: 'Load the statement while the support panel fails.',
    initial: {
      state: {type: 'PortalModules', statementPaymentId: 'p1', supportPanel: 'offline'},
      result: 'Synthetic fixture: statement p1 is available and the support panel is offline.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Support module", "Throws during coupled composition", "Page renderer"]
            ],
            result: 'Loading the support panel throws IOException.'
          },
          {
            moves: [
              ["Page renderer", "Statement never mounts", "Statement panel", "blocked"]
            ],
            result: "Coupled composition prevents the statement from rendering."
          }
        ],
        state: {type: 'PortalRender', statementVisible: false, statementPaymentId: null, supportStatus: 'error'}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Statement module", "Load payment P1", "UI compositor"]
            ],
            result: 'The independent statement module loads payment p1.'
          },
          {
            moves: [
              ["Support module", "Fail only within support panel", "UI compositor"],
              ["UI compositor", "Mount payment P1 independently", "Statement panel"]
            ],
            result: "The statement displays payment P1 despite the support failure."
          }
        ],
        state: {type: 'PortalRender', statementVisible: true, statementPaymentId: 'p1', supportStatus: 'unavailable'}
      }
    }
  },
  {
    id: 'model-view-controller',
    title: 'Preserve controller status in each receipt format',
    action: 'Render one accepted receipt in two formats.',
    initial: {
      state: {type: 'ReceiptModel', paymentId: 'p1', status: 'accepted', cents: 8000},
      result: 'Synthetic fixture: receipt p1 is accepted with 8,000 cents.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Controller", "Load accepted model", "Receipt renderer"]
            ],
            result: 'The controller supplies the accepted payment model to the first view.'
          },
          {
            moves: [
              ["Receipt renderer", "Infer settlement from positive cents", "Incorrect settled text"]
            ],
            result: "A view inferring settlement from a positive amount displays settled."
          }
        ],
        state: {type: 'ReceiptFormats', firstStatus: 'accepted', secondStatus: 'settled', controllerStatus: 'accepted'}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Controller", "Supply accepted model and select view", "Receipt model"]
            ],
            result: 'The controller supplies status accepted to the first renderer.'
          },
          {
            moves: [
              ["Receipt model", "Keep accepted in format A", "Full receipt view"],
              ["Receipt model", "Keep accepted in format B", "Status-only view"]
            ],
            result: "Both renderers preserve the controller's accepted status."
          }
        ],
        state: {type: 'ReceiptFormats', firstStatus: 'accepted', secondStatus: 'accepted', controllerStatus: 'accepted'}
      }
    }
  },
  {
    id: 'model-view-intent',
    title: 'Reject a stale response after newer settlement',
    action: 'Deliver the earlier pending response after the newer settlement response.',
    initial: {
      state: {type: 'ReloadIntent', paymentId: 'p1', currentStatus: 'pending', latestRequest: 0},
      result: 'Synthetic fixture: two receipt reloads are ready for payment p1.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["New request 2", "Returns settled first", "Arrival-order view"]
            ],
            result: 'Request 2 returns settled before request 1 returns.'
          },
          {
            moves: [
              ["Earlier request 1", "Pending arrives late and overwrites", "Arrival-order view"]
            ],
            result: "The old response replaces the settled result with pending."
          }
        ],
        state: {type: 'ReloadResult', currentStatus: 'pending', appliedRequest: 1, staleResponseAccepted: true}
      },
      reference: {
        steps: [
          {
            moves: [
              ["New request 2", "Match latest intent and set settled", "View model"]
            ],
            result: 'Request 2 returns settled and becomes the latest response.'
          },
          {
            moves: [
              ["Earlier request 1", "Reject stale response", "View model", "blocked"]
            ],
            result: "The model rejects stale responses and retains the settled result."
          }
        ],
        state: {type: 'ReloadResult', currentStatus: 'settled', appliedRequest: 2, staleResponseAccepted: false}
      }
    }
  },
  {
    id: 'model-view-presenter',
    title: 'Present reconciliation states through a fake view',
    action: 'Present missing receipt data and then present a settled receipt.',
    initial: {
      state: {type: 'ReconciliationPresenter', receipt: null, browserAvailable: false, seen: []},
      result: 'Synthetic fixture: no receipt is loaded and no browser elements are available.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Presentation rule", "Look for #status in DOM", "Browser-dependent handler"]
            ],
            result: 'A DOM-only rule asks for #status while no browser is available.'
          },
          {
            moves: [
              ["Browser-dependent handler", "Cannot render in fake view", "Test failure"]
            ],
            result: "A DOM-dependent rule fails without browser elements."
          }
        ],
        state: {type: 'PresentationResult', error: 'InvalidOperationException', seen: [], browserRequired: true}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Missing receipt", "Decide no data", "Presenter"],
              ["Presenter", "Display empty state via interface", "Fake view"]
            ],
            result: 'The presenter sends no data to the fake view when the receipt is missing.'
          },
          {
            moves: [
              ["Settled receipt", "Decide settled text", "Presenter"],
              ["Presenter", "Display settled via same interface", "Fake view"]
            ],
            result: "A fake view observes no data followed by settled."
          }
        ],
        state: {type: 'PresentationResult', error: null, seen: ['no data', 'settled'], browserRequired: false}
      }
    }
  },
  {
    id: 'model-view-viewmodel',
    title: 'Pair binding feedback with server-side draft validation',
    action: 'Apply settlement to the view model and attempt an invalid draft submission.',
    initial: {
      state: {type: 'DraftViewModel', paymentId: 'p', amountCents: 8000, availableCents: 2000, canSubmit: true, status: 'accepted'},
      result: 'Synthetic fixture: an 8,000-cent draft exceeds the current 2,000-cent balance.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Apply settled", "Change CanSubmit in binding", "View model"]
            ],
            result: 'Applying settled updates CanSubmit to false and emits its binding notification.'
          },
          {
            moves: [
              ["Forged draft", "Treat UI flag as authorization", "Unchecked browser-only validation"]
            ],
            result: "The enabled flag alone lets an invalid draft pass."
          }
        ],
        state: {type: 'DraftSubmission', canSubmit: false, browserAccepted: true, serverRejected: false}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Apply settled", "Notify control to disable", "View model"],
              ["View model", "Publish CanSubmit false", "View binding"]
            ],
            result: 'Settlement updates the binding so CanSubmit is false.'
          },
          {
            moves: [
              ["8000-cent draft", "Revalidate against 2000 cents", "Server rule"],
              ["Server rule", "Reject invalid draft", "Caller"]
            ],
            result: "The binding disables submission, and authoritative revalidation independently rejects the draft."
          }
        ],
        state: {type: 'DraftSubmission', canSubmit: false, browserAccepted: false, serverRejected: true}
      }
    }
  },
  {
    id: 'naked-objects',
    title: 'Expose only explicit operator actions',
    action: 'List the operations available for an administrative record.',
    initial: {
      state: {type: 'AdminRecord', balanceCents: 8000, explicitActions: ['Refresh']},
      result: 'Synthetic fixture: the administrative record has a balance and an explicit Refresh action.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Admin model", "Reflect all public members", "Raw action picker"]
            ],
            result: 'Reflection over the raw record discovers its Balance setter.'
          },
          {
            moves: [
              ["Raw action picker", "Include set_Balance", "Operator screen"]
            ],
            result: "Exposing raw object members makes a balance setter available."
          }
        ],
        state: {type: 'OperatorActions', actions: ['Refresh', 'set_Balance'], balanceEditable: true}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Admin model", "Scan explicit action markers", "Operator action provider"]
            ],
            result: 'The action provider selects only members marked as operator actions.'
          },
          {
            moves: [
              ["Operator action provider", "Offer Refresh only", "Operator screen"]
            ],
            result: "The operator sees the supported Refresh action."
          }
        ],
        state: {type: 'OperatorActions', actions: ['Refresh'], balanceEditable: false}
      }
    }
  },
  {
    id: 'page-controller',
    title: 'Validate discrepancy identity in the page controller',
    action: 'Open a valid discrepancy identifier and a blank one.',
    initial: {
      state: {type: 'DiscrepancyPage', validId: 'p1', blankId: ' ', basePath: 'audit/'},
      result: 'Synthetic fixture: discrepancy p1 is valid and a blank identity must be rejected.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Blank ID", "Trim and concatenate route", "Copied page handler"]
            ],
            result: 'The copied route trims the blank identifier to an empty string.'
          },
          {
            moves: [
              ["Copied page handler", "Send incomplete audit path", "Audit lookup"]
            ],
            result: "Copied route logic accepts the blank identifier and builds an incomplete path."
          }
        ],
        state: {type: 'PageRouteResult', validPath: 'audit/p1', blankPath: 'audit/', blankRejected: false}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Valid ID P1", "Validate and delegate", "DivergencePage"],
              ["DivergencePage", "Route to audit/P1", "Audit lookup"]
            ],
            result: 'The controller validates and routes the valid identity as audit/p1.'
          },
          {
            moves: [
              ["Blank ID", "Reject before audit lookup", "DivergencePage", "blocked"]
            ],
            result: "The controller validates the identifier and routes the valid request."
          }
        ],
        state: {type: 'PageRouteResult', validPath: 'audit/p1', blankPath: null, blankRejected: true}
      }
    }
  },
  {
    id: 'page-object',
    title: 'Keep semantic receipt actions working across selector changes',
    action: 'Rename the submit and status selectors and repeat the same user-level actions.',
    initial: {
      state: {type: 'ReceiptPage', submitSelector: '#send', statusSelector: '#status', result: 'accepted'},
      result: 'Synthetic fixture: the receipt page exposes submit and accepted-status selectors.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Stale button selector", "Driver cannot find old element", "Page driver"]
            ],
            result: 'The page implementation still uses stale selector #old after a rename.'
          },
          {
            moves: [
              ["Test helper", "Suppress driver failure", "False success"]
            ],
            result: "A helper suppressing stale-selector errors reports success without a valid status."
          }
        ],
        state: {type: 'PageActionResult', reportedSuccess: true, status: null, selectorValid: false}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Test submits receipt", "Resolve current confirm selector", "ReceiptPageObject"],
              ["ReceiptPageObject", "Click current element", "Page driver"]
            ],
            result: 'The semantic Submit action uses the current #confirm selector.'
          },
          {
            moves: [
              ["Test reads status", "Use current status selector", "ReceiptPageObject"],
              ["ReceiptPageObject", "Return accepted", "Test workflow"]
            ],
            result: "Implementations with the current selectors submit and read the accepted status."
          }
        ],
        state: {type: 'PageActionResult', reportedSuccess: true, status: 'accepted', selectorValid: true}
      }
    }
  },
  {
    id: 'partial-response',
    title: 'Return requested receipt identity without loading its document',
    action: 'Request only the statement identity while a receipt document is available.',
    initial: {
      state: {type: 'PartialReceipt', paymentId: 'p1', requestedFields: ['id'], documentAvailable: true, documentReads: 0},
      result: 'Synthetic fixture: the request needs identity p1 while an optional receipt document is available.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Status-only projection", "Fetch document needlessly", "Document store"]
            ],
            result: 'The projection loads the available document while preparing the response.'
          },
          {
            moves: [
              ["Response writer", "Drop loaded document at serialization", "Partial response"]
            ],
            result: "Loading and then dropping the document produces one unnecessary read."
          }
        ],
        state: {type: 'PartialResponse', id: 'p1', documentIncluded: false, documentReads: 1}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Requested status and mandatory ID", "Select response fields", "Partial projection"]
            ],
            result: 'The projection returns mandatory identity p1 for the requested fields.'
          },
          {
            moves: [
              ["Partial projection", "Return identity and status", "Caller"],
              ["Partial projection", "Skip unrequested document read", "Document store", "blocked"]
            ],
            result: "The requested identity is returned with zero document reads."
          }
        ],
        state: {type: 'PartialResponse', id: 'p1', documentIncluded: false, documentReads: 0}
      }
    }
  },
  {
    id: 'presentation-model',
    title: 'Show customer text that reflects confirmation status',
    action: 'Display a locally accepted payment before and after confirmation.',
    initial: {
      state: {type: 'TrackingPayment', paymentId: 'p1', status: 'accepted', acceptedAtTick: 5, confirmedAtTick: 7},
      result: 'Synthetic fixture: payment p1 is locally accepted at tick 5 and confirms at tick 7.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Local acceptance", "Treat existing ID as final confirmation", "Tracking formatter"]
            ],
            result: 'The payment is accepted locally at tick 5 and is not yet settled.'
          },
          {
            moves: [
              ["Tracking formatter", "Display Payment confirmed too early", "Payer view"]
            ],
            result: "Local acceptance is labelled as confirmed."
          }
        ],
        state: {type: 'TrackingDisplay', labels: ['Payment confirmed'], status: 'accepted', confirmed: false}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Accepted payment at tick 5", "Derive Awaiting confirmation", "Presentation model"],
              ["Presentation model", "Render pending text", "Payer view"]
            ],
            result: 'At tick 5, accepted displays Awaiting confirmation.'
          },
          {
            moves: [
              ["Settled payment at tick 7", "Derive Payment confirmed", "Presentation model"],
              ["Presentation model", "Render confirmed text", "Payer view"]
            ],
            result: "Pending shows Awaiting confirmation and settlement shows Payment confirmed."
          }
        ],
        state: {type: 'TrackingDisplay', labels: ['Awaiting confirmation', 'Payment confirmed'], status: 'settled', confirmed: true}
      }
    }
  },
  {
    id: 'server-session',
    title: 'Resolve two device sessions to one payment intent',
    action: 'Submit the same payment from mobile and desktop sessions.',
    initial: {
      state: {type: 'DraftSessions', paymentId: 'p', amountCents: 8000, sessions: ['mobile', 'desktop'], effects: 0},
      result: 'Synthetic fixture: mobile and desktop each resume the same 8,000-cent payment draft.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Mobile session", "Key by session and admit P", "Submission store"]
            ],
            result: 'Mobile and desktop each restore the payment p draft.'
          },
          {
            moves: [
              ["Desktop session", "Different session ID admits another P", "Submission store"],
              ["Submission store", "Two effects total 16000", "Ledger"]
            ],
            result: "Using the session identity for the payment permits two 8,000-cent effects."
          }
        ],
        state: {type: 'SessionSubmission', sessionIds: ['mobile', 'desktop'], paymentEffects: 2, totalCents: 16000}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Mobile session", "Resolve logical payment P", "Intent registry"],
              ["Desktop session", "Resolve same logical payment P", "Intent registry"]
            ],
            result: 'Mobile and desktop restore the same logical payment key p.'
          },
          {
            moves: [
              ["Intent registry", "Apply one 8000-cent submission", "Ledger"],
              ["Intent registry", "Deduplicate other session's submit", "Duplicate effect", "blocked"]
            ],
            result: "Both sessions resolve one logical payment intent and only one effect."
          }
        ],
        state: {type: 'SessionSubmission', sessionIds: ['mobile', 'desktop'], paymentEffects: 1, totalCents: 8000}
      }
    }
  },
  {
    id: 'service-to-worker',
    title: 'Keep repeated receipt rendering free of financial effects',
    action: 'Render the same receipt twice.',
    initial: {
      state: {type: 'PortalDispatcher', paymentId: 'p', status: 'settled', queries: 0, debits: 0},
      result: 'Synthetic fixture: settled payment p is ready for two receipt reads.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Receipt request", "Pass receipt to side-effecting renderer", "View"]
            ],
            result: 'The first receipt render runs a debit in the view.'
          },
          {
            moves: [
              ["View", "Debit on each of two renders", "Unintended effects"]
            ],
            result: "Rendering triggers a debit on each read."
          }
        ],
        state: {type: 'ReceiptReads', status: 'settled', queries: 2, debits: 2}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Receipt request", "Dispatch lookup", "Query worker"],
              ["Query worker", "Return settled view model", "Renderer"]
            ],
            result: 'The first request dispatches a lookup and returns settled.'
          },
          {
            moves: [
              ["Repeat receipt request", "Query again", "Query worker"],
              ["Renderer", "Render status with no financial effect", "Display"]
            ],
            result: "The worker lookup is callable twice and rendering produces no financial effects."
          }
        ],
        state: {type: 'ReceiptReads', status: 'settled', queries: 2, debits: 0}
      }
    }
  },
  {
    id: 'session-facade',
    title: 'Return a detached support snapshot after its reads',
    action: 'Open a support snapshot and proceed with another operation.',
    initial: {
      state: {type: 'SupportRead', paymentId: 'p1', paymentStatus: 'settled', notice: null, nextOperation: 'ready'},
      result: 'Synthetic fixture: support can read settled payment p1 and an absent notice.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Support view", "Hold shared transaction during reads", "Lock"]
            ],
            result: 'The support view reads payment and notice while retaining a shared transaction.'
          },
          {
            moves: [
              ["Next operation", "Cannot acquire lock retained by session", "Lock", "blocked"]
            ],
            result: "Holding the support transaction open blocks the next operation."
          }
        ],
        state: {type: 'SupportSnapshot', paymentStatus: 'settled', notice: null, reads: 2, transactionHeld: true, nextOperation: 'blocked'}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Operator request", "Gather payment and optional notice", "SupportFacade"],
              ["SupportFacade", "Read settlement and notice", "Sources"]
            ],
            result: 'The facade reads payment and notice and builds a detached bundle.'
          },
          {
            moves: [
              ["SupportFacade", "Return detached settled bundle, notice missing", "Operator"]
            ],
            result: "The detached bundle returns after the reads and identifies the missing notice."
          }
        ],
        state: {type: 'SupportSnapshot', paymentStatus: 'settled', notice: null, reads: 2, transactionHeld: false, nextOperation: 'ready'}
      }
    }
  },
  {
    id: 'templateview',
    title: 'Format BRL for display and retain cents for accounting',
    action: 'Render a receipt for one cent and for a large amount in BRL.',
    initial: {
      state: {type: 'ReceiptAmounts', cents: [1, 123456789], culture: 'pt-BR'},
      result: 'Synthetic fixture: receipts contain 1 cent and 123,456,789 cents for pt-BR rendering.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Typed monetary amount", "Render localized currency text", "Receipt template"]
            ],
            result: 'The display formats the amounts as 0,01 and 1.234.567,89.'
          },
          {
            moves: [
              ["Localized text", "Fail when parsed as invariant integer", "Accounting code"]
            ],
            result: "Re-parsing the localized display text as invariant integers fails."
          }
        ],
        state: {type: 'ReceiptAmountsResult', display: ['0,01', '1.234.567,89'], accountingCents: [null, null], parseSucceeded: false}
      },
      reference: {
        steps: [
          {
            moves: [
              ["Integer cents", "Format only for display in pt-BR", "Receipt template"]
            ],
            result: 'The receipt displays 0,01 and 1.234.567,89 in pt-BR format.'
          },
          {
            moves: [
              ["Receipt template", "Render 0,01 and 1.234.567,89", "Receipt display"],
              ["Integer cents", "Preserve precise values", "Accounting code"]
            ],
            result: "The displayed amount is formatted and the original cent value remains available for accounting."
          }
        ],
        state: {type: 'ReceiptAmountsResult', display: ['0,01', '1.234.567,89'], accountingCents: [1, 123456789], parseSucceeded: true}
      }
    }
  },
  {
    id: 'view-helper',
    title: 'Format receipt fields without changing payment state',
    action: 'Format receipt time and the BRL amount for a known accepted payment.',
    initial: {
      state: {type: 'ReceiptView', paymentId: 'p1', status: 'accepted', cents: 8000, instant: '2024-01-01T12:30:00Z', offsetHours: -3},
      result: 'Synthetic fixture: accepted payment p1 is 8,000 cents at 12:30 UTC.'
    },
    branches: {
      counterexample: {
        steps: [
          {
            moves: [
              ["Accepted record", "Format local time correctly", "Mixed-purpose helper"]
            ],
            result: 'The helper formats the instant as 09:30 at the configured offset.'
          },
          {
            moves: [
              ["Mixed-purpose helper", "Invent settled state during formatting", "Incorrect receipt"]
            ],
            result: "A formatting helper invents a settled status."
          }
        ],
        state: {type: 'ReceiptViewResult', localTime: '09:30', amount: '80,00', originalStatus: 'settled', statePreserved: false}
      },
      reference: {
        steps: [
          {
            moves: [
              ["UTC instant", "Convert 12:30 to 09:30", "Time helper"],
              ["Integer cents", "Render 80,00 for display", "Money helper"]
            ],
            result: 'The helper formats 12:30 UTC as 09:30 at an offset of minus three hours.'
          },
          {
            moves: [
              ["Time helper", "Render presentation time", "Receipt view"],
              ["Money helper", "Render presentation money", "Receipt view"],
              ["Authoritative status", "Keep accepted", "Receipt view"]
            ],
            result: "The helper produces the expected time and amount while the original status stays accepted."
          }
        ],
        state: {type: 'ReceiptViewResult', localTime: '09:30', amount: '80,00', originalStatus: 'accepted', statePreserved: true}
      }
    }
  }
];

export const lessons = Object.fromEntries(entries.map(experiment => [
  experiment.id, {experiments: [tracedExperiment(experiment)]}
]));
