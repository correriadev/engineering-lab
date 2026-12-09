using InstantPayments.Lessons.Operations.Capacity;
using Xunit.Abstractions;

namespace InstantPayments.Lessons.Operations.Tests;

public class CapacityTests(ITestOutputHelper output)
{

    [Fact, Trait("Pattern", "Load Shedding")]
    public async Task Shed_new_optional_work_before_acknowledging_it()
    {
        var lane = new ReceiptBacklog(1);
        Assert.True(lane.TryAdmit(1));
        Assert.False(lane.TryAdmit(2));
        Assert.Equal(1, await lane.TakeAsync());
        Assert.True(lane.TryAdmit(3));
        var discardOldest = new Queue<int>(new[] { 1 });
        discardOldest.Dequeue(); discardOldest.Enqueue(2);
        Assert.DoesNotContain(1, discardOldest);
    }
}
