using InstantPayments.Lessons.Operations.Concurrency;

namespace InstantPayments.Lessons.Operations.Tests;

public class ConcurrencyTests
{

    [Fact, Trait("Pattern", "Monitor")]
    public void Two_waiters_cannot_consume_one_notification_twice()
    {
        var monitor = new PageMonitor(); monitor.Add(7);
        Assert.True(monitor.Get(out int id, TimeSpan.Zero)); Assert.Equal(7, id);
        Assert.False(monitor.Get(out _, TimeSpan.Zero));
        var raw = new Queue<int>([7]); bool signaled = true;
        if (signaled) raw.Dequeue();
        Assert.Throws<InvalidOperationException>(() => { if (signaled) raw.Dequeue(); });
    }
}
