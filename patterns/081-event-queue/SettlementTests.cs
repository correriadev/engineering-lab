using InstantPayments.Lessons.Core.Settlement;

namespace InstantPayments.Lessons.Core.Tests;

public sealed class SettlementTests
{
    private static readonly Change Paid = new("E1", "P1", Phase.Settled, 8000);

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
}
