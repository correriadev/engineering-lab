using InstantPayments.Lessons.Core.Settlement;

namespace InstantPayments.Lessons.Core.Tests;

public sealed class SettlementTests
{
    private static readonly Change Paid = new("E1", "P1", Phase.Settled, 8000);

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
}
