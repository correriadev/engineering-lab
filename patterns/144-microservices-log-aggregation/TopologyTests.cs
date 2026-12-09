using InstantPayments.Lessons.Operations.Topology;

namespace InstantPayments.Lessons.Operations.Tests;

public class TopologyTests
{

    [Fact, Trait("Pattern", "Microservices Log Aggregation")]
    public void Concurrent_payments_with_identical_times_have_separate_histories()
    {
        ServiceLog[] logs = [new("p2", 2, "worker", 7), new("p1", 2, "worker", 7), new("p1", 1, "api", 7)];
        Assert.Equal(new[] { "api", "worker" }, TraceLogs.ForPayment(logs, "p1").Select(e => e.Service));
        Assert.Equal(3, logs.Count(e => e.Tick == 7));
    }
}
