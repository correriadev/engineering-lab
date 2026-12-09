using InstantPayments.Lessons.Core.Settlement;

namespace InstantPayments.Lessons.Core.Tests;

public sealed class SettlementTests
{
    private static readonly Change Paid = new("E1", "P1", Phase.Settled, 8000);
    private static void SendNotice(Change _) => throw new IOException("offline");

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
}
