using InstantPayments.Lessons.Core.Settlement;

namespace InstantPayments.Lessons.Core.Tests;

public sealed class SettlementTests
{
    private static readonly Change Paid = new("E1", "P1", Phase.Settled, 8000);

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
}
