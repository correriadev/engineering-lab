using InstantPayments.Lessons.Core.Settlement;

namespace InstantPayments.Lessons.Core.Tests;

public sealed class SettlementTests
{
    private static readonly Change Paid = new("E1", "P1", Phase.Settled, 8000);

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
}
