using InstantPayments.Lessons.Operations.Topology;

namespace InstantPayments.Lessons.Operations.Tests;

public class TopologyTests
{

    [Fact, Trait("Pattern", "Health Check")]
    public void Outbox_can_accept_writes_during_an_isolated_broker_outage()
    {
        var health = new OutboxHealth(true, true, false);
        Assert.True(health.Alive); Assert.True(health.ReadyToAccept); Assert.False(health.ReadyToDeliver);
        var restartOnAnyFailure = !health.BrokerReachable || !health.DatabaseWritable;
        Assert.True(restartOnAnyFailure);
    }
}
