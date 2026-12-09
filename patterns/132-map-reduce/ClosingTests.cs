using InstantPayments.Lessons.Operations.Closing;

namespace InstantPayments.Lessons.Operations.Tests;

public class ClosingTests
{
    private static Movement[] Example() =>
        [new Credit(1, "A", 8000), new Credit(2, "A", 8000), new Refund(3, "A", 2000), new Credit(1, "A", 8000)];

    [Fact, Trait("Pattern", "MapReduce")]
    public void Cross_partition_retries_count_as_one_payment()
    {
        var rows = Example();
        Assert.Equal(14000, ClosingLedger.ParallelNet(rows, 3));
        Assert.Equal(22000, rows.Chunk(2).Sum(chunk => ClosingLedger.ByAccount(chunk).Values.Sum()));
    }
}
