using InstantPayments.Lessons.Operations.Capacity;
using Xunit.Abstractions;

namespace InstantPayments.Lessons.Operations.Tests;

public class CapacityTests(ITestOutputHelper output)
{
    [Fact, Trait("Pattern", "Backpressure")]
    public async Task Blocked_writer_resumes_only_when_a_slot_opens()
    {
        var backlog = new ReceiptBacklog(1);
        await backlog.AddAsync(1);
        var next = backlog.AddAsync(2);
        Assert.False(next.IsCompleted);
        var uncheckedInput = new Queue<int>(Enumerable.Range(1, 1000));
        Assert.Equal(1000, uncheckedInput.Count);
        Assert.Equal(1, await backlog.TakeAsync());
        await next;
        Assert.Equal(2, await backlog.TakeAsync());
    }
}
