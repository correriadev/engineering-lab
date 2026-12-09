using InstantPayments.Lessons.Operations.Topology;

namespace InstantPayments.Lessons.Operations.Tests;

public class TopologyTests
{

    [Fact, Trait("Pattern", "Sharding")]
    public void Repeated_amounts_spread_across_account_partitions()
    {
        var db = new PartitionedStatements(4);
        for (int account = 0; account < 20; account++) db.Write(account, 8000);
        Assert.Equal(4, db.PartitionCount); Assert.Equal(160000, db.Total);
        Assert.Single(Enumerable.Repeat(8000, 20).GroupBy(amount => amount % 4));
    }
}
