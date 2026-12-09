using InstantPayments.Lessons.Operations.Topology;

namespace InstantPayments.Lessons.Operations.Tests;

public class TopologyTests
{

    [Fact, Trait("Pattern", "Microservices Pattern - Self-Registration")]
    public void Only_workers_that_renewed_their_lease_remain_discoverable()
    {
        var directory = new WorkerDirectory(); directory.Heartbeat("a", 4); directory.Heartbeat("b", 5);
        directory.Heartbeat("b", 10);
        Assert.Equal(new[] { "b" }, directory.Active(5));
        var neverExpires = new HashSet<string>();
        void Register(string node) => neverExpires.Add(node);
        Register("a"); Register("b"); Register("b");
        Assert.Contains("a", neverExpires.Except(directory.Active(5)));
    }
}
