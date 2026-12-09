using InstantPayments.Lessons.Core.Settlement;

namespace InstantPayments.Lessons.Core.Tests;

public sealed class SettlementTests
{
    private static readonly Change Paid = new("E1", "P1", Phase.Settled, 8000);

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
}
