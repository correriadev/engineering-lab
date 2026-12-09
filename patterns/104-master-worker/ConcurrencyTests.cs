using InstantPayments.Lessons.Operations.Concurrency;

namespace InstantPayments.Lessons.Operations.Tests;

public class ConcurrencyTests
{

    [Fact, Trait("Pattern", "Master-Worker")]
    public void Lost_assignment_is_returned_until_acknowledged()
    {
        var partitions = new Partitions([7]); Assert.Equal(7, partitions.Assign("a"));
        partitions.Lost("a"); Assert.Equal(7, partitions.Assign("b"));
        partitions.Done("b"); Assert.Null(partitions.Assign("c"));
        var ackAtDispatch = new Queue<int>([7]); ackAtDispatch.Dequeue(); Assert.Empty(ackAtDispatch);
    }
}
