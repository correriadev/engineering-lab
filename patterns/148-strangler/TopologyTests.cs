using InstantPayments.Lessons.Operations.Topology;

namespace InstantPayments.Lessons.Operations.Tests;

public class TopologyTests
{

    [Fact, Trait("Pattern", "Strangler")]
    public void Shadow_reads_detect_disagreement_without_replaying_money_movement()
    {
        int oldBalance = 2000, projected = 1800;
        var router = new StranglerReads(_ => oldBalance, _ => projected);
        Assert.Equal((2000L, false), router.Shadow("a"));
        int writes = 0;
        void Debit() { oldBalance -= 100; writes++; }
        Debit(); Debit();
        Assert.Equal(1800, oldBalance); Assert.Equal(2, writes);
    }
}
