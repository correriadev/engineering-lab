using Pix.Lessons.Core.Settlement;
using Pix.Lessons.Core.Policies;
using Pix.Lessons.Core.Persistence;

namespace Pix.Lessons.Core.Tests;

public sealed class SettlementTests
{
    private static readonly Change Paid = new("E1", "P1", Phase.Settled, 8000);
    private static readonly Entry Row = new("P1", "B", 8000, 1);

    [Fact]
    public void CommandKeepsIdentityAcrossRetry()
    {
        var effects = new Dictionary<string, long>();
        var original = new TransferCommand("intent-1", 8000);
        Assert.True(original.Execute(effects));
        Assert.False(original.Execute(effects));
        (original with { IntentId = Guid.NewGuid().ToString() }).Execute(effects);
        Assert.Equal(16000, effects.Values.Sum());
    }

    [Fact]
    public void CqrsDoesNotAuthorizeFromLaggingProjection()
    {
        var wallet = new Wallet(10000);
        var view = new LedgerReadModel(10000);
        wallet.Reserve(8000);
        wallet.Confirm(8000);
        Assert.True(view.Available >= 5000);
        Assert.Throws<InvalidOperationException>(() => wallet.Reserve(5000));
        view.On(Paid);
        Assert.Equal(wallet.Available, view.Available);
    }

    [Fact]
    public void CommanderResumesFromRecordedStep()
    {
        int sends = 0;
        void Send(string _) { sends++; throw new TimeoutException(); }
        var checkpoints = new Dictionary<string, Phase>();
        Assert.Equal(Phase.Pending, new SettlementCoordinator(checkpoints, Send, _ => Phase.Settled).Run("P1"));
        Assert.Equal(Phase.Settled, new SettlementCoordinator(checkpoints, Send, _ => Phase.Settled).Run("P1"));
        Assert.Equal(1, sends);
        new SettlementCoordinator(new Dictionary<string, Phase>(), Send, _ => Phase.Settled).Run("P1");
        Assert.Equal(2, sends);
    }

    [Fact]
    public void DataBusDeliversImmutableNoticeAndIdentifiesReaders()
    {
        var bus = new ReconciliationBus();
        var received = new List<Change>();
        using var export = bus.Subscribe("export", received.Add);
        using var ledger = bus.Subscribe("ledger", received.Add);
        Assert.Equal(new[] { "export", "ledger" }, bus.Publish(Paid).Order());
        Assert.All(received, e => Assert.Equal(8000, e.Cents));
        var shared = new Dictionary<string, long> { { "amount", 8000 } };
        void OneSubscriber() => shared["amount"] = 0;
        OneSubscriber();
        Assert.Equal(0, shared["amount"]);
    }

    [Fact]
    public void EventAggregatorUnsubscribesClosedPanel()
    {
        var hub = new EventAggregator();
        int calls = 0;
        var previous = hub.Listen<Change>(_ => calls++);
        var other = hub.Listen<string>(_ => calls++);
        previous.Dispose();
        using var panel = hub.Listen<Change>(_ => calls++);
        hub.Notify(Paid);
        Assert.Equal(1, calls);
        _ = hub.Listen<Change>(_ => calls++); // Reopened view forgets to dispose its subscription.
        hub.Notify(Paid);
        Assert.Equal(3, calls);
        other.Dispose();
    }

    [Fact]
    public void EventQueueIsBoundedAndNeedsADurableSource()
    {
        var queue = new StatusQueue(1);
        Change[] history = [Paid, Paid with { EventId = "E2", PaymentId = "P2" }];
        Assert.True(queue.Offer(history[0]));
        Assert.False(queue.Offer(history[1]));
        queue = new StatusQueue(1); // Process-local queue lost on restart.
        Assert.False(queue.Take(out _));
        foreach (var e in history)
        {
            Assert.True(queue.Offer(e));
            Assert.True(queue.Take(out var actual));
            Assert.Equal(e, actual);
        }
    }

    [Fact]
    public void EventSourcingRebuildsStateWithoutNewTransfer()
    {
        Change[] history = [Paid, Paid, Paid with { EventId = "E2", PaymentId = "P2", Cents = 1000 }];
        Assert.Equal(1000, LedgerReadModel.Replay(10000, history).Available);
        var externalCalls = new List<string>();
        foreach (var entry in history) externalCalls.Add(entry.PaymentId); // Effectful replay sends P1 twice.
        Assert.Equal(2, externalCalls.Count(x => x == "P1"));
    }

    [Fact]
    public async Task EventBasedAsyncCancelsWaitWithoutCancellingPayment()
    {
        var wallet = new Wallet(10000);
        wallet.Reserve(8000);
        var feed = new SettlementFeed();
        using var cancellation = new CancellationTokenSource();
        var noLongerInterested = feed.WaitForAsync("P1", cancellation.Token);
        var otherSubscriber = feed.WaitForAsync("P1", default);
        cancellation.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => noLongerInterested);
        Assert.Equal(8000, wallet.Held);
        feed.Publish(Paid);
        Assert.Equal(Paid, await otherSubscriber);
        wallet.Release(8000); // Incorrectly translate cancellation of interest into cancellation of the Pix.
        Assert.Throws<InvalidOperationException>(() => wallet.Confirm(8000));
    }

    [Fact]
    public void EventDrivenPaymentSurvivesNoticeFailure()
    {
        var topic = new Topic();
        var ledger = topic.Subscribe();
        var notices = topic.Subscribe();
        topic.Publish(Paid);
        var view = new LedgerReadModel(10000);
        Assert.Throws<IOException>(() => SendNotice(notices.Dequeue()));
        view.On(ledger.Dequeue());
        Assert.Equal(2000, view.Available);
        var coupled = new LedgerReadModel(10000);
        void WithRequiredNotice(Change e) { SendNotice(e); coupled.On(e); }
        Assert.Throws<IOException>(() => WithRequiredNotice(Paid));
        Assert.Equal(10000, coupled.Available);
    }
    private static void SendNotice(Change _) => throw new IOException("offline");

    [Fact]
    public void MediatorRoutesMoneyRulesToWallet()
    {
        var wallet = new Wallet(10000);
        var mediator = new PixMediator((_, c) => { wallet.Reserve(c); return true; }, _ => wallet.Available);
        Assert.True(mediator.Handle(new Reserve("A", 8000)));
        Assert.Equal(2000, mediator.Handle(new Balance("A")));
        Assert.Throws<InvalidOperationException>(() => mediator.Handle(new Reserve("A", 3000)));
        long mediatorOwnedBalance = 10000;
        mediatorOwnedBalance -= 3000; // Duplicated financial rules in a separate mediator diverge.
        Assert.NotEqual(wallet.Available, mediatorOwnedBalance);
    }

    [Fact]
    public void MementoRestoresOnlyTheUnsubmittedDraft()
    {
        var draft = new PaymentDraft { To = "B", Cents = 8000 };
        var saved = draft.Save();
        draft.To = "C";
        draft.Restore(saved);
        Assert.Equal("B", draft.To);
        var external = new LedgerReadModel(10000);
        external.On(Paid);
        var unsafeBalances = new Stack<long>();
        long localAvailable = 10000;
        void DebitKeepingUndo(long cents)
        {
            unsafeBalances.Push(localAvailable);
            localAvailable -= cents;
        }
        DebitKeepingUndo(8000);
        localAvailable = unsafeBalances.Pop();
        Assert.Equal(10000, localAvailable);
        Assert.Equal(2000, external.Available);
    }

    private static void Persistent(Action<DaoFactory> test)
    {
        var dir = Directory.CreateTempSubdirectory("pix-events-");
        try { test(new DaoFactory(Path.Combine(dir.FullName, "events.db"))); }
        finally { dir.Delete(true); }
    }

    [Fact]
    public void IdempotentConsumerRecordsEffectAndInboxTogether()
    {
        Persistent(factory =>
        {
            using (var db = factory.Open()) factory.For(db).Consume("E1", Row);
            using var restarted = factory.Open();
            factory.For(restarted).Consume("E1", Row);
            Assert.Equal(8000, restarted.Scalar("SELECT sum(cents) FROM debits"));
            // Split-commit inbox crash window: retry sees the marker, but financial effect never landed.
            restarted.Execute("INSERT INTO inbox VALUES('E2')");
            factory.For(restarted).Consume("E2", Row with { Id = "P2" });
            Assert.Equal(0, restarted.Scalar("SELECT count(*) FROM debits WHERE id='P2'"));
        });
    }

    [Fact]
    public void MicroservicesMessagingPreservesIdentityAcrossVersions()
    {
        const string v1 = """{"v":1,"id":"E1","payment":"P1","cents":8000}""";
        const string v2 = """{"v":2,"eventId":"E1","payment":"P1","cents":8000,"extra":true}""";
        Assert.Equal(Envelope.Read(v1), Envelope.Read(v2));
        var deliveryOne = (Envelope.Read(v1), DateTimeOffset.UnixEpoch);
        var deliveryTwo = (Envelope.Read(v2), DateTimeOffset.UnixEpoch.AddSeconds(1));
        Assert.NotEqual(deliveryOne, deliveryTwo);
    }

    [Fact]
    public void ObserverFailureCannotHideOtherObservers()
    {
        var observers = new LocalObservers();
        var view = new LedgerReadModel(10000);
        observers.Add(SendNotice);
        observers.Add(view.On);
        Assert.Single(observers.Emit(Paid));
        Assert.Equal(2000, view.Available);
        var skipped = new LedgerReadModel(10000);
        Action<Change> directly = SendNotice;
        directly += skipped.On;
        Assert.Throws<IOException>(() => directly(Paid));
        Assert.Equal(10000, skipped.Available);
    }

    [Fact]
    public void PoisonPillDrainsAcceptedWorkBeforeStopping()
    {
        var worker = new ExportWorker();
        worker.Submit("P1"); worker.Submit("P2"); worker.Close();
        Assert.False(worker.Submit("P3"));
        Assert.Equal(new[] { "P1", "P2" }, worker.Drain());
        var loose = new Queue<ExportItem>([new ExportItem.Payment("P1"), new ExportItem.Stop(), new ExportItem.Payment("P2")]);
        while (loose.Dequeue() is not ExportItem.Stop) { }
        Assert.IsType<ExportItem.Payment>(Assert.Single(loose));
    }

    [Fact]
    public void PollingPublisherAdvancesDurableCursorWithEffect()
    {
        Persistent(factory =>
        {
            using (var db = factory.Open())
            {
                var reader = new PollingLedger(db);
                reader.Initialize();
                db.Execute("INSERT INTO feed VALUES(1,'P1',8000),(2,'P2',400),(3,'P3',50)");
                Assert.Equal(1, reader.Poll(1));
                Assert.Throws<IOException>(() => reader.Poll(1, () => throw new IOException("before checkpoint")));
            }
            using var recovered = factory.Open();
            var resumed = new PollingLedger(recovered);
            Assert.Equal(1, recovered.Scalar("SELECT position FROM cursor"));
            Assert.Equal(1, resumed.Poll(1));
            Assert.Equal(8400, recovered.Scalar("SELECT sum(cents) FROM debits"));

            // A consumer that acknowledges the third feed record before consolidating loses it after restart.
            recovered.Execute("UPDATE cursor SET position=3");
            Assert.Equal(0, resumed.Poll(1));
            Assert.Equal(0, recovered.Scalar("SELECT count(*) FROM debits WHERE id='P3'"));
        });
    }

    [Fact]
    public void PublishSubscribeGivesEachConsumerItsOwnBacklog()
    {
        var topic = new Topic();
        var receipts = topic.Subscribe();
        var audit = topic.Subscribe();
        topic.Publish(Paid);
        Assert.Equal(Paid, receipts.Dequeue());
        Assert.Equal(Paid, audit.Dequeue());
        var shared = new Queue<Change>([Paid]);
        shared.Dequeue();
        Assert.False(shared.TryDequeue(out _));
    }

    [Fact]
    public void SagaDoesNotCompensateAnUnknownOutcome()
    {
        var wallet = new Wallet(10000);
        wallet.Reserve(8000);
        new SettlementAnswer.Unknown().Apply(wallet, 8000);
        new SettlementAnswer.Confirmed().Apply(wallet, 8000);
        Assert.Equal((2000L, 8000L), (wallet.Available, wallet.Debited));
        var premature = new Wallet(10000);
        premature.Reserve(8000);
        new SettlementAnswer.Rejected().Apply(premature, 8000);
        Assert.Throws<InvalidOperationException>(() => new SettlementAnswer.Confirmed().Apply(premature, 8000));
        Assert.Equal(10000, premature.Available);
    }

    [Fact]
    public void StateRejectsLateTransitionFromTerminalOutcome()
    {
        var state = new PaymentState();
        Phase[] arrivals = [Phase.Pending, Phase.Settled, Phase.Pending];
        foreach (var phase in arrivals) state.Accept(phase);
        Assert.Equal(Phase.Settled, state.Current);
        Assert.Equal(Phase.Pending, arrivals.Last());
    }

    [Fact]
    public void TransactionalOutboxRetainsMessageAfterProducerRestart()
    {
        Persistent(factory =>
        {
            using (var writer = factory.Open()) factory.For(writer).SaveHold(Row);
            using var relay = factory.Open(); // Separate connection/process lifetime; broker not part of this exercise.
            Assert.Equal("P1", Assert.Single(relay.Read("SELECT id FROM outbox", r => r.GetString(0))));
            new PaymentDao(relay).Add(Row with { Id = "P2" });
            Assert.Equal(1, relay.Scalar("SELECT count(*) FROM payments LEFT JOIN outbox USING(id) WHERE outbox.id IS NULL"));
        });
    }
}
