# Catálogo executável do Pix

Selecione o padrão no Test Explorer pelo método da última coluna. Os experimentos de estruturas, linguagem e apresentação têm fronteiras próprias. As provas de transporte, transação e retomada estão nas suítes de integração e E2E. A descrição específica do contraponto está no [roteiro](roteiro.md).

## 01 · Iniciação e comprovante

| Padrão | Código | Teste xUnit |
|---|---|---|
| Abstract Document | [Initiation](../lessons/Pix.Lessons.Core/Initiation.cs) | [AbstractDocumentReadsOlderReceipt](../tests/Pix.Lessons.Core.Tests/InitiationTests.cs#L10) |
| Abstract Factory | [Initiation](../lessons/Pix.Lessons.Core/Initiation.cs) | [AbstractFactoryKeepsValidatorAndEncoderCompatible](../tests/Pix.Lessons.Core.Tests/InitiationTests.cs#L21) |
| Bridge | [Initiation](../lessons/Pix.Lessons.Core/Initiation.cs) | [BridgeAddsFormatAcrossTwoChannels](../tests/Pix.Lessons.Core.Tests/InitiationTests.cs#L31) |
| Builder | [Initiation](../lessons/Pix.Lessons.Core/Initiation.cs) | [BuilderKeepsFirstPaymentIndependent](../tests/Pix.Lessons.Core.Tests/InitiationTests.cs#L54) |
| Component | [Initiation](../lessons/Pix.Lessons.Core/Initiation.cs) | [ComponentCanAdvanceClockWithoutSending](../tests/Pix.Lessons.Core.Tests/InitiationTests.cs#L68) |
| Converter | [Initiation](../lessons/Pix.Lessons.Core/Initiation.cs) | [ConverterPreservesCentavos](../tests/Pix.Lessons.Core.Tests/InitiationTests.cs#L87) |
| Curiously Recurring Template Pattern (CRTP) | [Initiation](../lessons/Pix.Lessons.Core/Initiation.cs) | [CrtpPreservesSpecificBuilderType](../tests/Pix.Lessons.Core.Tests/InitiationTests.cs#L97) |
| Extension Objects | [Initiation](../lessons/Pix.Lessons.Core/Initiation.cs) | [ExtensionObjectsAdvertiseOptionalLookup](../tests/Pix.Lessons.Core.Tests/InitiationTests.cs#L109) |
| Factory | [Initiation](../lessons/Pix.Lessons.Core/Initiation.cs) | [FactoryRefusesUnrecognizedMode](../tests/Pix.Lessons.Core.Tests/InitiationTests.cs#L120) |
| Factory Kit | [Initiation](../lessons/Pix.Lessons.Core/Initiation.cs) | [FactoryKitDetectsMissingRouteBeforeReserving](../tests/Pix.Lessons.Core.Tests/InitiationTests.cs#L129) |
| Factory Method | [Initiation](../lessons/Pix.Lessons.Core/Initiation.cs) | [FactoryMethodLetsIssuerChooseFormat](../tests/Pix.Lessons.Core.Tests/InitiationTests.cs#L140) |
| Fluent Interface | [Initiation](../lessons/Pix.Lessons.Core/Initiation.cs) | [FluentInterfaceRejectsMissingAmount](../tests/Pix.Lessons.Core.Tests/InitiationTests.cs#L152) |
| Immutable | [Initiation](../lessons/Pix.Lessons.Core/Initiation.cs) | [ImmutableSnapshotKeepsPriorAmount](../tests/Pix.Lessons.Core.Tests/InitiationTests.cs#L162) |
| Money | [Initiation](../lessons/Pix.Lessons.Core/Initiation.cs) | [MoneyAccumulatesExactCents](../tests/Pix.Lessons.Core.Tests/InitiationTests.cs#L175) |
| Parameter Object | [Initiation](../lessons/Pix.Lessons.Core/Initiation.cs) | [ParameterObjectKeepsTheRolesDistinct](../tests/Pix.Lessons.Core.Tests/InitiationTests.cs#L190) |
| Private Class Data | [Initiation](../lessons/Pix.Lessons.Core/Initiation.cs) | [PrivateClassDataProtectsReservation](../tests/Pix.Lessons.Core.Tests/InitiationTests.cs#L201) |
| Property | [Initiation](../lessons/Pix.Lessons.Core/Initiation.cs) | [PropertyTracksKeyAndExtensionType](../tests/Pix.Lessons.Core.Tests/InitiationTests.cs#L213) |
| Prototype | [Initiation](../lessons/Pix.Lessons.Core/Initiation.cs) | [PrototypeCopiesMutableNotes](../tests/Pix.Lessons.Core.Tests/InitiationTests.cs#L226) |
| Role Object | [Initiation](../lessons/Pix.Lessons.Core/Initiation.cs) | [RoleObjectPreservesParticipantIdentity](../tests/Pix.Lessons.Core.Tests/InitiationTests.cs#L238) |
| Step Builder | [Initiation](../lessons/Pix.Lessons.Core/Initiation.cs) | [StepBuilderOnlyExposesTheNextStage](../tests/Pix.Lessons.Core.Tests/InitiationTests.cs#L247) |
| Type Object | [Initiation](../lessons/Pix.Lessons.Core/Initiation.cs) | [TypeObjectAddsChannelWithItsOwnLimit](../tests/Pix.Lessons.Core.Tests/InitiationTests.cs#L264) |
| Value Object | [Initiation](../lessons/Pix.Lessons.Core/Initiation.cs) | [ValueObjectNormalizesAccountIdentity](../tests/Pix.Lessons.Core.Tests/InitiationTests.cs#L274) |

## 02 · Saldo, limites e validação

| Padrão | Código | Teste xUnit |
|---|---|---|
| Bytecode | [Policies](../lessons/Pix.Lessons.Core/Policies.cs) | [BytecodeRejectsUnknownOpcode](../tests/Pix.Lessons.Core.Tests/PolicyTests.cs#L11) |
| Chain of Responsibility | [Policies](../lessons/Pix.Lessons.Core/Policies.cs) | [ChainOfResponsibilityMustVisitTheLimitCheck](../tests/Pix.Lessons.Core.Tests/PolicyTests.cs#L24) |
| Collecting Parameter | [Policies](../lessons/Pix.Lessons.Core/Policies.cs) | [CollectingParameterKeepsPaymentId](../tests/Pix.Lessons.Core.Tests/PolicyTests.cs#L35) |
| Combinator | [Policies](../lessons/Pix.Lessons.Core/Policies.cs) | [CombinatorPreservesAllRequiredPredicates](../tests/Pix.Lessons.Core.Tests/PolicyTests.cs#L44) |
| Currying | [Policies](../lessons/Pix.Lessons.Core/Policies.cs) | [CurryingKeepsProfileLimitStable](../tests/Pix.Lessons.Core.Tests/PolicyTests.cs#L58) |
| Decorator | [Policies](../lessons/Pix.Lessons.Core/Policies.cs) | [DecoratorCountsPhysicalAttempts](../tests/Pix.Lessons.Core.Tests/PolicyTests.cs#L71) |
| Domain Model | [Policies](../lessons/Pix.Lessons.Core/Policies.cs) | [DomainModelProtectsReservationsFromDoubleRelease](../tests/Pix.Lessons.Core.Tests/PolicyTests.cs#L88) |
| Filterer | [Policies](../lessons/Pix.Lessons.Core/Policies.cs) | [FiltererPreservesBaseSetForIndependentQueries](../tests/Pix.Lessons.Core.Tests/PolicyTests.cs#L102) |
| Function Composition | [Policies](../lessons/Pix.Lessons.Core/Policies.cs) | [FunctionCompositionDoesNotChangeTheMonetaryUnit](../tests/Pix.Lessons.Core.Tests/PolicyTests.cs#L115) |
| Interpreter | [Policies](../lessons/Pix.Lessons.Core/Policies.cs) | [InterpreterRespectsGrouping](../tests/Pix.Lessons.Core.Tests/PolicyTests.cs#L126) |
| Monad | [Policies](../lessons/Pix.Lessons.Core/Policies.cs) | [MonadPreservesFirstFailureAndSkipsTheDebit](../tests/Pix.Lessons.Core.Tests/PolicyTests.cs#L136) |
| Notification | [Policies](../lessons/Pix.Lessons.Core/Policies.cs) | [NotificationReportsAllProblemsBeforeApplyingEffects](../tests/Pix.Lessons.Core.Tests/PolicyTests.cs#L148) |
| Null Object | [Policies](../lessons/Pix.Lessons.Core/Policies.cs) | [NullObjectIsSafeForOptionalNoticeOnly](../tests/Pix.Lessons.Core.Tests/PolicyTests.cs#L162) |
| Rule Engine | [Policies](../lessons/Pix.Lessons.Core/Policies.cs) | [RuleEngineCanExplainPriorVersion](../tests/Pix.Lessons.Core.Tests/PolicyTests.cs#L175) |
| Special Case | [Policies](../lessons/Pix.Lessons.Core/Policies.cs) | [SpecialCaseLeavesUncertainOutcomeReserved](../tests/Pix.Lessons.Core.Tests/PolicyTests.cs#L189) |
| Specification | [Policies](../lessons/Pix.Lessons.Core/Policies.cs) | [SpecificationKeepsApiAndWorkerAligned](../tests/Pix.Lessons.Core.Tests/PolicyTests.cs#L204) |
| Strategy | [Policies](../lessons/Pix.Lessons.Core/Policies.cs) | [StrategyReplacesWholeAuthorizationPolicy](../tests/Pix.Lessons.Core.Tests/PolicyTests.cs#L212) |
| Template Method | [Policies](../lessons/Pix.Lessons.Core/Policies.cs) | [TemplateMethodValidatesEveryImportFormat](../tests/Pix.Lessons.Core.Tests/PolicyTests.cs#L223) |
| Transaction Script | [Policies](../lessons/Pix.Lessons.Core/Policies.cs) | [TransactionScriptCannotReserveTwiceAgainstTheSameFunds](../tests/Pix.Lessons.Core.Tests/PolicyTests.cs#L236) |

## 03 · Participante e diretório simulados

| Padrão | Código | Teste xUnit |
|---|---|---|
| Adapter | [ParticipantContracts](../lessons/Pix.Lessons.Core/ParticipantContracts.cs) | [AdapterMapsOnlyKnownStatuses](../tests/Pix.Lessons.Core.Tests/ParticipantTests.cs#L15) |
| Anti-Corruption Layer | [ParticipantContracts](../lessons/Pix.Lessons.Core/ParticipantContracts.cs) | [AntiCorruptionLayerNormalizesBothProviders](../tests/Pix.Lessons.Core.Tests/ParticipantTests.cs#L23) |
| Business Delegate | [ParticipantContracts](../lessons/Pix.Lessons.Core/ParticipantContracts.cs) | [BusinessDelegateKeepsChannelResolutionConsistent](../tests/Pix.Lessons.Core.Tests/ParticipantTests.cs#L32) |
| Context Object | [ParticipantContracts](../lessons/Pix.Lessons.Core/ParticipantContracts.cs) | [ContextObjectPreservesInterleavedRequests](../tests/Pix.Lessons.Core.Tests/ParticipantTests.cs#L46) |
| Data Transfer Object (DTO) | [ParticipantContracts](../lessons/Pix.Lessons.Core/ParticipantContracts.cs) | [DtoExcludesInternalReservationKey](../tests/Pix.Lessons.Core.Tests/ParticipantTests.cs#L64) |
| Dynamic Proxy | [ParticipantContracts](../lessons/Pix.Lessons.Core/ParticipantContracts.cs) | [DynamicProxyPreservesCancellationAndObservesCall](../tests/Pix.Lessons.Core.Tests/ParticipantTests.cs#L73) |
| Facade | [ParticipantContracts](../lessons/Pix.Lessons.Core/ParticipantContracts.cs) | [FacadeExposesMissingReceipt](../tests/Pix.Lessons.Core.Tests/ParticipantTests.cs#L88) |
| Gateway | [ParticipantContracts](../lessons/Pix.Lessons.Core/ParticipantContracts.cs) | [GatewayLooksUpIdentityAfterLostResponse](../tests/Pix.Lessons.Core.Tests/ParticipantTests.cs#L98) |
| Proxy | [ParticipantContracts](../lessons/Pix.Lessons.Core/ParticipantContracts.cs) | [ProxyPartitionsCacheByDocumentAndOwner](../tests/Pix.Lessons.Core.Tests/ParticipantTests.cs#L115) |
| Separated Interface | [ParticipantContracts](../lessons/Pix.Lessons.Core/ParticipantContracts.cs) | [SeparatedInterfaceAllowsAlternateImplementations](../tests/Pix.Lessons.Core.Tests/ParticipantTests.cs#L129) |
| Service Stub | [ParticipantContracts](../lessons/Pix.Lessons.Core/ParticipantContracts.cs) | [ServiceStubFacesIndependentWireExamples](../tests/Pix.Lessons.Core.Tests/ParticipantTests.cs#L140) |
| Tolerant Reader | [ParticipantContracts](../lessons/Pix.Lessons.Core/ParticipantContracts.cs) | [TolerantReaderAcceptsExtrasRequiresIdentity](../tests/Pix.Lessons.Core.Tests/ParticipantTests.cs#L152) |
| Virtual Proxy | [ParticipantContracts](../lessons/Pix.Lessons.Core/ParticipantContracts.cs) | [VirtualProxyDefersDocumentLoad](../tests/Pix.Lessons.Core.Tests/ParticipantTests.cs#L162) |

## 04 · Razão, reserva e persistência

| Padrão | Código | Teste xUnit |
|---|---|---|
| Composite Entity | [Ledger](../lessons/Pix.Lessons.Core/Ledger.cs) | [CompositeEntityAbortsHeaderAndChildrenTogether](../tests/Pix.Lessons.Core.Tests/PersistenceTests.cs#L21) |
| DAO Factory | [Ledger](../lessons/Pix.Lessons.Core/Ledger.cs) | [DaoFactoryKeepsWritersInTheSameProfile](../tests/Pix.Lessons.Core.Tests/PersistenceTests.cs#L33) |
| Data Access Object (DAO) | [Ledger](../lessons/Pix.Lessons.Core/Ledger.cs) | [DaoLimitsReadScopeWithoutAuthorizingMoney](../tests/Pix.Lessons.Core.Tests/PersistenceTests.cs#L45) |
| Data Mapper | [Ledger](../lessons/Pix.Lessons.Core/Ledger.cs) | [DataMapperKeepsScaleIdentityAndVersion](../tests/Pix.Lessons.Core.Tests/PersistenceTests.cs#L58) |
| Identity Map | [Ledger](../lessons/Pix.Lessons.Core/Ledger.cs) | [IdentityMapIsScopedToOneSession](../tests/Pix.Lessons.Core.Tests/PersistenceTests.cs#L67) |
| Lazy Loading | [Ledger](../lessons/Pix.Lessons.Core/Ledger.cs) | [LazyLoadingAvoidsOneDatabaseReadPerListItem](../tests/Pix.Lessons.Core.Tests/PersistenceTests.cs#L79) |
| Metadata Mapping | [Ledger](../lessons/Pix.Lessons.Core/Ledger.cs) | [MetadataMappingRetainsHistoricalExternalId](../tests/Pix.Lessons.Core.Tests/PersistenceTests.cs#L95) |
| Optimistic Offline Lock | [Ledger](../lessons/Pix.Lessons.Core/Ledger.cs) | [OptimisticOfflineLockRejectsStaleWriter](../tests/Pix.Lessons.Core.Tests/PersistenceTests.cs#L105) |
| Repository | [Ledger](../lessons/Pix.Lessons.Core/Ledger.cs) | [RepositoryEnforcesPositiveReservation](../tests/Pix.Lessons.Core.Tests/PersistenceTests.cs#L120) |
| Serialized Entity | [Ledger](../lessons/Pix.Lessons.Core/Ledger.cs) | [SerializedEntityReadsPreviousSchemaAfterRename](../tests/Pix.Lessons.Core.Tests/PersistenceTests.cs#L129) |
| Serialized LOB | [Ledger](../lessons/Pix.Lessons.Core/Ledger.cs) | [SerializedLobNeedsSeparateSearchableFields](../tests/Pix.Lessons.Core.Tests/PersistenceTests.cs#L138) |
| Single Table Inheritance | [Ledger](../lessons/Pix.Lessons.Core/Ledger.cs) | [SingleTableInheritanceRejectsHybridMovements](../tests/Pix.Lessons.Core.Tests/PersistenceTests.cs#L162) |
| Table Inheritance | [Ledger](../lessons/Pix.Lessons.Core/Ledger.cs) | [TableInheritanceRequiresTheBaseRecord](../tests/Pix.Lessons.Core.Tests/PersistenceTests.cs#L176) |
| Table Module | [Ledger](../lessons/Pix.Lessons.Core/Ledger.cs) | [TableModuleReconcilesOnlyTheSelectedParticipant](../tests/Pix.Lessons.Core.Tests/PersistenceTests.cs#L192) |
| Unit of Work | [Ledger](../lessons/Pix.Lessons.Core/Ledger.cs) | [UnitOfWorkIncludesDurableOutbox](../tests/Pix.Lessons.Core.Tests/PersistenceTests.cs#L205) |
| Version Number | [Ledger](../lessons/Pix.Lessons.Core/Ledger.cs) | [VersionNumberIgnoresOldProjectionUpdate](../tests/Pix.Lessons.Core.Tests/PersistenceTests.cs#L218) |
| Write-Ahead Log | [Ledger](../lessons/Pix.Lessons.Core/Ledger.cs) | [WriteAheadLogRecoversAfterFlushBeforeProjection](../tests/Pix.Lessons.Core.Tests/PersistenceTests.cs#L232) |

## 05 · Liquidação, eventos e conciliação

| Padrão | Código | Teste xUnit |
|---|---|---|
| Command | [Settlement](../lessons/Pix.Lessons.Core/Settlement.cs) | [CommandKeepsIdentityAcrossRetry](../tests/Pix.Lessons.Core.Tests/SettlementTests.cs#L13) |
| Command Query Responsibility Segregation (CQRS) | [Settlement](../lessons/Pix.Lessons.Core/Settlement.cs) | [CqrsDoesNotAuthorizeFromLaggingProjection](../tests/Pix.Lessons.Core.Tests/SettlementTests.cs#L24) |
| Commander | [Settlement](../lessons/Pix.Lessons.Core/Settlement.cs) | [CommanderResumesFromRecordedStep](../tests/Pix.Lessons.Core.Tests/SettlementTests.cs#L37) |
| Data Bus | [Settlement](../lessons/Pix.Lessons.Core/Settlement.cs) | [DataBusDeliversImmutableNoticeAndIdentifiesReaders](../tests/Pix.Lessons.Core.Tests/SettlementTests.cs#L50) |
| Event Aggregator | [Settlement](../lessons/Pix.Lessons.Core/Settlement.cs) | [EventAggregatorUnsubscribesClosedPanel](../tests/Pix.Lessons.Core.Tests/SettlementTests.cs#L65) |
| Event Queue | [Settlement](../lessons/Pix.Lessons.Core/Settlement.cs) | [EventQueueIsBoundedAndNeedsADurableSource](../tests/Pix.Lessons.Core.Tests/SettlementTests.cs#L82) |
| Event Sourcing | [Settlement](../lessons/Pix.Lessons.Core/Settlement.cs) | [EventSourcingRebuildsStateWithoutNewTransfer](../tests/Pix.Lessons.Core.Tests/SettlementTests.cs#L99) |
| Event-Based Asynchronous | [Settlement](../lessons/Pix.Lessons.Core/Settlement.cs) | [EventBasedAsyncCancelsWaitWithoutCancellingPayment](../tests/Pix.Lessons.Core.Tests/SettlementTests.cs#L109) |
| Event-Driven Architecture | [Settlement](../lessons/Pix.Lessons.Core/Settlement.cs) | [EventDrivenPaymentSurvivesNoticeFailure](../tests/Pix.Lessons.Core.Tests/SettlementTests.cs#L127) |
| Mediator | [Settlement](../lessons/Pix.Lessons.Core/Settlement.cs) | [MediatorRoutesMoneyRulesToWallet](../tests/Pix.Lessons.Core.Tests/SettlementTests.cs#L145) |
| Memento | [Settlement](../lessons/Pix.Lessons.Core/Settlement.cs) | [MementoRestoresOnlyTheUnsubmittedDraft](../tests/Pix.Lessons.Core.Tests/SettlementTests.cs#L158) |
| Microservices Idempotent Consumer | [Settlement](../lessons/Pix.Lessons.Core/Settlement.cs) | [IdempotentConsumerRecordsEffectAndInboxTogether](../tests/Pix.Lessons.Core.Tests/SettlementTests.cs#L179) |
| Microservices Messaging | [Settlement](../lessons/Pix.Lessons.Core/Settlement.cs) | [MicroservicesMessagingPreservesIdentityAcrossVersions](../tests/Pix.Lessons.Core.Tests/SettlementTests.cs#L195) |
| Observer | [Settlement](../lessons/Pix.Lessons.Core/Settlement.cs) | [ObserverFailureCannotHideOtherObservers](../tests/Pix.Lessons.Core.Tests/SettlementTests.cs#L206) |
| Poison Pill | [Settlement](../lessons/Pix.Lessons.Core/Settlement.cs) | [PoisonPillDrainsAcceptedWorkBeforeStopping](../tests/Pix.Lessons.Core.Tests/SettlementTests.cs#L222) |
| Polling Pub/Sub | [Settlement](../lessons/Pix.Lessons.Core/Settlement.cs) | [PollingPublisherAdvancesDurableCursorWithEffect](../tests/Pix.Lessons.Core.Tests/SettlementTests.cs#L234) |
| Publish-Subscribe | [Settlement](../lessons/Pix.Lessons.Core/Settlement.cs) | [PublishSubscribeGivesEachConsumerItsOwnBacklog](../tests/Pix.Lessons.Core.Tests/SettlementTests.cs#L261) |
| Saga | [Settlement](../lessons/Pix.Lessons.Core/Settlement.cs) | [SagaDoesNotCompensateAnUnknownOutcome](../tests/Pix.Lessons.Core.Tests/SettlementTests.cs#L275) |
| State | [Settlement](../lessons/Pix.Lessons.Core/Settlement.cs) | [StateRejectsLateTransitionFromTerminalOutcome](../tests/Pix.Lessons.Core.Tests/SettlementTests.cs#L290) |
| Transactional Outbox | [Settlement](../lessons/Pix.Lessons.Core/Settlement.cs) | [TransactionalOutboxRetainsMessageAfterProducerRestart](../tests/Pix.Lessons.Core.Tests/SettlementTests.cs#L300) |

## 06 · Concorrência e processamento de extrato

| Padrão | Código | Teste xUnit |
|---|---|---|
| Active Object | [Concurrency](../lessons/Pix.Lessons.Operations/Concurrency.cs) | [Blocked_command_preserves_mailbox_order_while_bypass_reorders_effects](../tests/Pix.Lessons.Operations.Tests/ConcurrencyTests.cs#L12) |
| Actor Model | [Concurrency](../lessons/Pix.Lessons.Operations/Concurrency.cs) | [Restart_rebuilds_account_from_committed_messages](../tests/Pix.Lessons.Operations.Tests/ConcurrencyTests.cs#L24) |
| Async Method Invocation | [Concurrency](../lessons/Pix.Lessons.Operations/Concurrency.cs) | [Caller_observes_the_operation_that_fails_later](../tests/Pix.Lessons.Operations.Tests/ConcurrencyTests.cs#L38) |
| Balking | [Concurrency](../lessons/Pix.Lessons.Operations/Concurrency.cs) | [Refusal_is_scoped_to_the_running_batch](../tests/Pix.Lessons.Operations.Tests/ConcurrencyTests.cs#L49) |
| Callback | [Concurrency](../lessons/Pix.Lessons.Operations/Concurrency.cs) | [Response_is_bound_to_the_original_payment_identity](../tests/Pix.Lessons.Operations.Tests/ConcurrencyTests.cs#L59) |
| Double-Checked Locking | [Concurrency](../lessons/Pix.Lessons.Operations/Concurrency.cs) | [Factory_is_called_once_and_readers_get_initialized_codes](../tests/Pix.Lessons.Operations.Tests/ConcurrencyTests.cs#L71) |
| Fork/Join | [Concurrency](../lessons/Pix.Lessons.Operations/Concurrency.cs) | [Joining_half_open_chunks_does_not_double_count_the_boundary](../tests/Pix.Lessons.Operations.Tests/ConcurrencyTests.cs#L85) |
| Guarded Suspension | [Concurrency](../lessons/Pix.Lessons.Operations/Concurrency.cs) | [Waiting_reader_does_not_hold_the_account_lock_and_can_cancel](../tests/Pix.Lessons.Operations.Tests/ConcurrencyTests.cs#L93) |
| Half-Sync/Half-Async | [Concurrency](../lessons/Pix.Lessons.Operations/Concurrency.cs) | [Only_admitted_work_opens_a_transaction](../tests/Pix.Lessons.Operations.Tests/ConcurrencyTests.cs#L105) |
| Leader-Followers | [Concurrency](../lessons/Pix.Lessons.Operations/Concurrency.cs) | [Next_follower_can_accept_while_previous_leader_processes](../tests/Pix.Lessons.Operations.Tests/ConcurrencyTests.cs#L118) |
| Lockable Object | [Concurrency](../lessons/Pix.Lessons.Operations/Concurrency.cs) | [Per_instance_lock_cannot_protect_two_independent_hosts](../tests/Pix.Lessons.Operations.Tests/ConcurrencyTests.cs#L130) |
| Master-Worker | [Concurrency](../lessons/Pix.Lessons.Operations/Concurrency.cs) | [Lost_assignment_is_returned_until_acknowledged](../tests/Pix.Lessons.Operations.Tests/ConcurrencyTests.cs#L139) |
| Monitor | [Concurrency](../lessons/Pix.Lessons.Operations/Concurrency.cs) | [Two_waiters_cannot_consume_one_notification_twice](../tests/Pix.Lessons.Operations.Tests/ConcurrencyTests.cs#L148) |
| Object Pool | [Concurrency](../lessons/Pix.Lessons.Operations/Concurrency.cs) | [Next_export_cannot_read_previous_receipt_bytes](../tests/Pix.Lessons.Operations.Tests/ConcurrencyTests.cs#L159) |
| Producer-Consumer | [Concurrency](../lessons/Pix.Lessons.Operations/Concurrency.cs) | [Producer_must_wait_for_consumer_capacity](../tests/Pix.Lessons.Operations.Tests/ConcurrencyTests.cs#L168) |
| Promise | [Concurrency](../lessons/Pix.Lessons.Operations/Concurrency.cs) | [Timeout_and_cancellation_are_not_payment_success](../tests/Pix.Lessons.Operations.Tests/ConcurrencyTests.cs#L178) |
| Reactor | [Concurrency](../lessons/Pix.Lessons.Operations/Concurrency.cs) | [Dispatching_a_slow_connection_does_not_hold_up_a_ready_connection](../tests/Pix.Lessons.Operations.Tests/ConcurrencyTests.cs#L192) |
| Thread-Pool Executor | [Concurrency](../lessons/Pix.Lessons.Operations/Concurrency.cs) | [Queued_exports_do_not_acquire_every_slot](../tests/Pix.Lessons.Operations.Tests/ConcurrencyTests.cs#L203) |
| Thread-Specific Storage | [Concurrency](../lessons/Pix.Lessons.Operations/Concurrency.cs) | [Logical_context_can_be_carried_to_another_thread](../tests/Pix.Lessons.Operations.Tests/ConcurrencyTests.cs#L214) |

## 07 · Capacidade e dependências lentas

| Padrão | Código | Teste xUnit |
|---|---|---|
| Backpressure | [Capacity](../lessons/Pix.Lessons.Operations/Capacity.cs) | [Blocked_writer_resumes_only_when_a_slot_opens](../tests/Pix.Lessons.Operations.Tests/CapacityTests.cs#L9) |
| Bulkhead | [Capacity](../lessons/Pix.Lessons.Operations/Capacity.cs) | [Exports_cannot_take_payment_capacity](../tests/Pix.Lessons.Operations.Tests/CapacityTests.cs#L23) |
| Circuit Breaker | [Capacity](../lessons/Pix.Lessons.Operations/Capacity.cs) | [Open_circuit_suppresses_traffic_and_probes_after_cooldown](../tests/Pix.Lessons.Operations.Tests/CapacityTests.cs#L34) |
| Fallback | [Capacity](../lessons/Pix.Lessons.Operations/Capacity.cs) | [Fallback_exposes_age_and_source_instead_of_assuming_success](../tests/Pix.Lessons.Operations.Tests/CapacityTests.cs#L51) |
| Fan-Out/Fan-In | [Capacity](../lessons/Pix.Lessons.Operations/Capacity.cs) | [Partial_close_identifies_missing_source](../tests/Pix.Lessons.Operations.Tests/CapacityTests.cs#L64) |
| Load Shedding | [Capacity](../lessons/Pix.Lessons.Operations/Capacity.cs) | [Shed_new_optional_work_before_acknowledging_it](../tests/Pix.Lessons.Operations.Tests/CapacityTests.cs#L78) |
| Queue-Based Load Leveling | [Capacity](../lessons/Pix.Lessons.Operations/Capacity.cs) | [Restart_preserves_unacknowledged_receipt_jobs](../tests/Pix.Lessons.Operations.Tests/CapacityTests.cs#L91) |
| Rate Limiting | [Capacity](../lessons/Pix.Lessons.Operations/Capacity.cs) | [Clients_have_independent_windows](../tests/Pix.Lessons.Operations.Tests/CapacityTests.cs#L107) |
| Retry | [Capacity](../lessons/Pix.Lessons.Operations/Capacity.cs) | [Retry_keeps_identity_across_loss_after_commit](../tests/Pix.Lessons.Operations.Tests/CapacityTests.cs#L117) |
| Throttling | [Capacity](../lessons/Pix.Lessons.Operations/Capacity.cs) | [Export_pacing_keeps_interactive_work_available_between_ticks](../tests/Pix.Lessons.Operations.Tests/CapacityTests.cs#L143) |

## 08 · Fechamento e simulação em memória

| Padrão | Código | Teste xUnit |
|---|---|---|
| Acyclic Visitor | [Closing](../lessons/Pix.Lessons.Operations/Closing.cs) | [Refund_audit_only_accepts_its_optional_movement_interface](../tests/Pix.Lessons.Operations.Tests/ClosingTests.cs#L18) |
| Collection Pipeline | [Closing](../lessons/Pix.Lessons.Operations/Closing.cs) | [Distinct_identity_preserves_independent_equal_amounts](../tests/Pix.Lessons.Operations.Tests/ClosingTests.cs#L29) |
| Composite | [Closing](../lessons/Pix.Lessons.Operations/Closing.cs) | [Nested_batch_cannot_charge_same_payment_twice](../tests/Pix.Lessons.Operations.Tests/ClosingTests.cs#L37) |
| Data Locality | [Closing](../lessons/Pix.Lessons.Operations/Closing.cs) | [Contiguous_and_linked_scans_must_consume_identical_inputs](../tests/Pix.Lessons.Operations.Tests/ClosingTests.cs#L46) |
| Dirty Flag | [Closing](../lessons/Pix.Lessons.Operations/Closing.cs) | [Refund_invalidates_a_previously_materialized_total](../tests/Pix.Lessons.Operations.Tests/ClosingTests.cs#L57) |
| Double Buffer | [Closing](../lessons/Pix.Lessons.Operations/Closing.cs) | [Concurrent_reader_sees_previous_snapshot_while_next_is_built](../tests/Pix.Lessons.Operations.Tests/ClosingTests.cs#L71) |
| Double Dispatch | [Closing](../lessons/Pix.Lessons.Operations/Closing.cs) | [Movement_and_analysis_types_change_the_computed_value](../tests/Pix.Lessons.Operations.Tests/ClosingTests.cs#L88) |
| Flyweight | [Closing](../lessons/Pix.Lessons.Operations/Closing.cs) | [Amount_is_extrinsic_while_immutable_institution_is_shared](../tests/Pix.Lessons.Operations.Tests/ClosingTests.cs#L98) |
| Game Loop | [Closing](../lessons/Pix.Lessons.Operations/Closing.cs) | [Three_virtual_ticks_do_not_depend_on_wall_time](../tests/Pix.Lessons.Operations.Tests/ClosingTests.cs#L111) |
| Iterator | [Closing](../lessons/Pix.Lessons.Operations/Closing.cs) | [Watermark_and_cursor_preserve_page_membership_after_insert](../tests/Pix.Lessons.Operations.Tests/ClosingTests.cs#L127) |
| MapReduce | [Closing](../lessons/Pix.Lessons.Operations/Closing.cs) | [Cross_partition_retries_count_as_one_payment](../tests/Pix.Lessons.Operations.Tests/ClosingTests.cs#L141) |
| Pipeline | [Closing](../lessons/Pix.Lessons.Operations/Closing.cs) | [Malformed_last_row_cannot_publish_an_incomplete_close](../tests/Pix.Lessons.Operations.Tests/ClosingTests.cs#L149) |
| Spatial Partition | [Closing](../lessons/Pix.Lessons.Operations/Closing.cs) | [Near_point_in_adjacent_cell_is_included](../tests/Pix.Lessons.Operations.Tests/ClosingTests.cs#L164) |
| Update Method | [Closing](../lessons/Pix.Lessons.Operations/Closing.cs) | [Reordering_entities_preserves_due_payments](../tests/Pix.Lessons.Operations.Tests/ClosingTests.cs#L173) |
| Visitor | [Closing](../lessons/Pix.Lessons.Operations/Closing.cs) | [Financial_audit_accounts_for_every_movement_type](../tests/Pix.Lessons.Operations.Tests/ClosingTests.cs#L187) |

## 09 · Operação e topologia

| Padrão | Código | Teste xUnit |
|---|---|---|
| Ambassador | [Topology](../lessons/Pix.Lessons.Operations/Topology.cs) | [Client_and_egress_proxy_share_attempt_budget](../tests/Pix.Lessons.Operations.Tests/TopologyTests.cs#L11) |
| Caching | [Topology](../lessons/Pix.Lessons.Operations/Topology.cs) | [Cached_read_expires_and_cannot_authorize_a_second_payment](../tests/Pix.Lessons.Operations.Tests/TopologyTests.cs#L24) |
| Feature Toggle | [Topology](../lessons/Pix.Lessons.Operations/Topology.cs) | [Pin_assignment_for_a_payment_across_percentage_changes](../tests/Pix.Lessons.Operations.Tests/TopologyTests.cs#L37) |
| Health Check | [Topology](../lessons/Pix.Lessons.Operations/Topology.cs) | [Outbox_can_accept_writes_during_an_isolated_broker_outage](../tests/Pix.Lessons.Operations.Tests/TopologyTests.cs#L47) |
| Leader Election | [Topology](../lessons/Pix.Lessons.Operations/Topology.cs) | [Former_leader_cannot_overwrite_the_new_cursor](../tests/Pix.Lessons.Operations.Tests/TopologyTests.cs#L56) |
| Microservices API Gateway | [Topology](../lessons/Pix.Lessons.Operations/Topology.cs) | [Gateway_preserves_identity_when_routing_an_initiation](../tests/Pix.Lessons.Operations.Tests/TopologyTests.cs#L69) |
| Microservices Distributed Tracing | [Topology](../lessons/Pix.Lessons.Operations/Topology.cs) | [Two_broker_deliveries_link_back_to_the_publication](../tests/Pix.Lessons.Operations.Tests/TopologyTests.cs#L92) |
| Microservices Log Aggregation | [Topology](../lessons/Pix.Lessons.Operations/Topology.cs) | [Concurrent_payments_with_identical_times_have_separate_histories](../tests/Pix.Lessons.Operations.Tests/TopologyTests.cs#L107) |
| Microservices Pattern - Self-Registration | [Topology](../lessons/Pix.Lessons.Operations/Topology.cs) | [Only_workers_that_renewed_their_lease_remain_discoverable](../tests/Pix.Lessons.Operations.Tests/TopologyTests.cs#L115) |
| Registry | [Topology](../lessons/Pix.Lessons.Operations/Topology.cs) | [Adapter_collision_and_missing_key_are_observable](../tests/Pix.Lessons.Operations.Tests/TopologyTests.cs#L127) |
| Sharding | [Topology](../lessons/Pix.Lessons.Operations/Topology.cs) | [Repeated_amounts_spread_across_account_partitions](../tests/Pix.Lessons.Operations.Tests/TopologyTests.cs#L138) |
| Strangler | [Topology](../lessons/Pix.Lessons.Operations/Topology.cs) | [Shadow_reads_detect_disagreement_without_replaying_money_movement](../tests/Pix.Lessons.Operations.Tests/TopologyTests.cs#L147) |

## 10 · Princípios e composição em C#

| Padrão | Código | Teste xUnit |
|---|---|---|
| Arrange/Act/Assert | [Composition](../lessons/Pix.Lessons.Operations/Composition.cs) | [Isolate_duplicate_input_from_an_unrelated_network_failure](../tests/Pix.Lessons.Operations.Tests/CompositionTests.cs#L27) |
| Clean Architecture | [Composition](../lessons/Pix.Lessons.Operations/Composition.cs) | [Monetary_rule_has_no_http_or_persistence_parameter](../tests/Pix.Lessons.Operations.Tests/CompositionTests.cs#L49) |
| Delegation | [Composition](../lessons/Pix.Lessons.Operations/Composition.cs) | [Channels_delegate_key_normalization_to_one_type](../tests/Pix.Lessons.Operations.Tests/CompositionTests.cs#L61) |
| Dependency Injection | [Composition](../lessons/Pix.Lessons.Operations/Composition.cs) | [Clock_and_balance_source_are_configurable_for_replay](../tests/Pix.Lessons.Operations.Tests/CompositionTests.cs#L71) |
| Execute Around | [Composition](../lessons/Pix.Lessons.Operations/Composition.cs) | [Scope_releases_reader_on_parse_error](../tests/Pix.Lessons.Operations.Tests/CompositionTests.cs#L80) |
| Hexagonal Architecture | [Composition](../lessons/Pix.Lessons.Operations/Composition.cs) | [Both_lookup_adapters_pass_the_same_status_contract](../tests/Pix.Lessons.Operations.Tests/CompositionTests.cs#L91) |
| Layered Architecture | [Composition](../lessons/Pix.Lessons.Operations/Composition.cs) | [Presentation_obtains_available_balance_via_read_only_service](../tests/Pix.Lessons.Operations.Tests/CompositionTests.cs#L101) |
| Marker Interface | [Composition](../lessons/Pix.Lessons.Operations/Composition.cs) | [New_marked_message_still_requires_effect_deduplication](../tests/Pix.Lessons.Operations.Tests/CompositionTests.cs#L110) |
| Monolithic Architecture | [Composition](../lessons/Pix.Lessons.Operations/Composition.cs) | [Modules_in_one_host_share_an_authoritative_balance_through_its_owner](../tests/Pix.Lessons.Operations.Tests/CompositionTests.cs#L121) |
| Monostate | [Composition](../lessons/Pix.Lessons.Operations/Composition.cs) | [Two_objects_with_static_fields_leak_configuration](../tests/Pix.Lessons.Operations.Tests/CompositionTests.cs#L135) |
| Multiton | [Composition](../lessons/Pix.Lessons.Operations/Composition.cs) | [Clients_are_reused_per_participant_and_old_keys_evicted](../tests/Pix.Lessons.Operations.Tests/CompositionTests.cs#L144) |
| Mute Idiom | [Composition](../lessons/Pix.Lessons.Operations/Composition.cs) | [Optional_delivery_failure_is_observable_and_financial_failure_propagates](../tests/Pix.Lessons.Operations.Tests/CompositionTests.cs#L155) |
| Object Mother | [Composition](../lessons/Pix.Lessons.Operations/Composition.cs) | [Two_pending_fixtures_have_independent_balances](../tests/Pix.Lessons.Operations.Tests/CompositionTests.cs#L164) |
| Onion Architecture | [Composition](../lessons/Pix.Lessons.Operations/Composition.cs) | [Reservation_runs_with_an_in_memory_adapter_and_domain_types](../tests/Pix.Lessons.Operations.Tests/CompositionTests.cs#L173) |
| Resource Acquisition Is Initialization (RAII) | [Composition](../lessons/Pix.Lessons.Operations/Composition.cs) | [Cancellation_disposes_the_owned_stream](../tests/Pix.Lessons.Operations.Tests/CompositionTests.cs#L183) |
| Servant | [Composition](../lessons/Pix.Lessons.Operations/Composition.cs) | [One_masking_servant_formats_two_receipt_types_without_modifying_finances](../tests/Pix.Lessons.Operations.Tests/CompositionTests.cs#L195) |
| Service Layer | [Composition](../lessons/Pix.Lessons.Operations/Composition.cs) | [Initiation_enforces_immutable_intent_and_lookup_has_no_money_effect](../tests/Pix.Lessons.Operations.Tests/CompositionTests.cs#L205) |
| Service Locator | [Composition](../lessons/Pix.Lessons.Operations/Composition.cs) | [Missing_runtime_registration_surfaces_during_resolution](../tests/Pix.Lessons.Operations.Tests/CompositionTests.cs#L215) |
| Singleton | [Composition](../lessons/Pix.Lessons.Operations/Composition.cs) | [Shared_codebook_is_immutable_but_process_dedup_disappears_on_restart](../tests/Pix.Lessons.Operations.Tests/CompositionTests.cs#L225) |
| Subclass Sandbox | [Composition](../lessons/Pix.Lessons.Operations/Composition.cs) | [Simulated_partner_can_emit_outcomes_without_access_to_psp_ledger](../tests/Pix.Lessons.Operations.Tests/CompositionTests.cs#L233) |
| Trampoline | [Composition](../lessons/Pix.Lessons.Operations/Composition.cs) | [Long_reference_chain_finishes_with_constant_call_stack_and_detects_cycle](../tests/Pix.Lessons.Operations.Tests/CompositionTests.cs#L243) |
| Twin | [Composition](../lessons/Pix.Lessons.Operations/Composition.cs) | [Reader_and_exporter_share_one_source_of_receipt_status](../tests/Pix.Lessons.Operations.Tests/CompositionTests.cs#L255) |

## 11 · Portal do pagador e da conciliação

| Padrão | Código | Teste xUnit |
|---|---|---|
| Backends For Frontends | [Portal](../lessons/Pix.Lessons.Operations/Portal.cs) | [Payer_and_operator_share_the_same_authoritative_payment_status](../tests/Pix.Lessons.Operations.Tests/PortalTests.cs#L30) |
| Bloc | [Portal](../lessons/Pix.Lessons.Operations/Portal.cs) | [Double_click_keeps_intent_until_confirmation](../tests/Pix.Lessons.Operations.Tests/PortalTests.cs#L39) |
| Client Session | [Portal](../lessons/Pix.Lessons.Operations/Portal.cs) | [Browser_draft_must_be_revalidated_against_server_balance](../tests/Pix.Lessons.Operations.Tests/PortalTests.cs#L47) |
| Composite View | [Portal](../lessons/Pix.Lessons.Operations/Portal.cs) | [Receipt_survives_timeline_failure_as_a_distinct_section](../tests/Pix.Lessons.Operations.Tests/PortalTests.cs#L56) |
| Flux | [Portal](../lessons/Pix.Lessons.Operations/Portal.cs) | [Logged_actions_replay_the_same_state_after_late_arrival](../tests/Pix.Lessons.Operations.Tests/PortalTests.cs#L64) |
| Front Controller | [Portal](../lessons/Pix.Lessons.Operations/Portal.cs) | [Unmapped_routes_are_explicit_and_domain_rules_are_delegated](../tests/Pix.Lessons.Operations.Tests/PortalTests.cs#L73) |
| Intercepting Filter | [Portal](../lessons/Pix.Lessons.Operations/Portal.cs) | [Log_receives_redacted_data_even_when_handler_fails](../tests/Pix.Lessons.Operations.Tests/PortalTests.cs#L84) |
| Microservices Aggregator | [Portal](../lessons/Pix.Lessons.Operations/Portal.cs) | [Aggregating_a_failed_notice_does_not_reclassify_the_payment](../tests/Pix.Lessons.Operations.Tests/PortalTests.cs#L95) |
| Microservices Client-Side UI Composition | [Portal](../lessons/Pix.Lessons.Operations/Portal.cs) | [Independent_portal_modules_mount_when_neighbour_is_unavailable](../tests/Pix.Lessons.Operations.Tests/PortalTests.cs#L105) |
| Model-View-Controller (MVC) | [Portal](../lessons/Pix.Lessons.Operations/Portal.cs) | [Both_receipt_formats_preserve_controller_model_status](../tests/Pix.Lessons.Operations.Tests/PortalTests.cs#L116) |
| Model-View-Intent (MVI) | [Portal](../lessons/Pix.Lessons.Operations/Portal.cs) | [Older_reload_cannot_replace_newer_confirmation](../tests/Pix.Lessons.Operations.Tests/PortalTests.cs#L125) |
| Model-View-Presenter (MVP) | [Portal](../lessons/Pix.Lessons.Operations/Portal.cs) | [Presenter_handles_missing_data_without_a_browser](../tests/Pix.Lessons.Operations.Tests/PortalTests.cs#L134) |
| Model-View-ViewModel | [Portal](../lessons/Pix.Lessons.Operations/Portal.cs) | [Binding_updates_disabled_state_while_server_revalidates_amount](../tests/Pix.Lessons.Operations.Tests/PortalTests.cs#L144) |
| Naked Objects | [Portal](../lessons/Pix.Lessons.Operations/Portal.cs) | [Only_explicit_operator_actions_appear_on_administrative_screen](../tests/Pix.Lessons.Operations.Tests/PortalTests.cs#L158) |
| Page Controller | [Portal](../lessons/Pix.Lessons.Operations/Portal.cs) | [Divergence_page_validates_identity_before_delegating](../tests/Pix.Lessons.Operations.Tests/PortalTests.cs#L167) |
| Page Object | [Portal](../lessons/Pix.Lessons.Operations/Portal.cs) | [Semantic_submit_and_read_work_after_selector_rename](../tests/Pix.Lessons.Operations.Tests/PortalTests.cs#L176) |
| Partial Response | [Portal](../lessons/Pix.Lessons.Operations/Portal.cs) | [Unrequested_document_is_never_loaded_and_identity_is_mandatory](../tests/Pix.Lessons.Operations.Tests/PortalTests.cs#L195) |
| Presentation Model | [Portal](../lessons/Pix.Lessons.Operations/Portal.cs) | [Local_acceptance_and_confirmation_have_different_customer_text](../tests/Pix.Lessons.Operations.Tests/PortalTests.cs#L205) |
| Server Session | [Portal](../lessons/Pix.Lessons.Operations/Portal.cs) | [Resuming_same_intent_on_two_devices_preserves_single_submission](../tests/Pix.Lessons.Operations.Tests/PortalTests.cs#L214) |
| Service to Worker | [Portal](../lessons/Pix.Lessons.Operations/Portal.cs) | [Rendering_again_cannot_reissue_payment](../tests/Pix.Lessons.Operations.Tests/PortalTests.cs#L226) |
| Session Facade | [Portal](../lessons/Pix.Lessons.Operations/Portal.cs) | [Support_read_returns_a_detached_bundle_to_the_operator](../tests/Pix.Lessons.Operations.Tests/PortalTests.cs#L236) |
| Template View | [Portal](../lessons/Pix.Lessons.Operations/Portal.cs) | [Receipt_template_handles_brazilian_cents_without_reading_rendered_money](../tests/Pix.Lessons.Operations.Tests/PortalTests.cs#L245) |
| View Helper | [Portal](../lessons/Pix.Lessons.Operations/Portal.cs) | [Formatting_changes_neither_instant_nor_financial_state](../tests/Pix.Lessons.Operations.Tests/PortalTests.cs#L254) |
