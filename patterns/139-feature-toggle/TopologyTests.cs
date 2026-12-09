using InstantPayments.Lessons.Operations.Topology;

namespace InstantPayments.Lessons.Operations.Tests;

public class TopologyTests
{

    [Fact, Trait("Pattern", "Feature Toggle")]
    public void Pin_assignment_for_a_payment_across_percentage_changes()
    {
        string id = "P1"; var pinned = new Dictionary<string, bool>();
        bool Route(string payment, int percent) =>
            pinned.TryGetValue(payment, out var old) ? old : pinned[payment] = Rollout.ForPayment(payment, percent);
        Assert.False(Route(id, 0)); Assert.False(Route(id, 100)); Assert.True(Route("P2", 100));
        Assert.NotEqual(Rollout.ForPayment(id, 0), Rollout.ForPayment(id, 100));
    }
}
