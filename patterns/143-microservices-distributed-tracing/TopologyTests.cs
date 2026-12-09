using System.Diagnostics;
using InstantPayments.Lessons.Operations.Topology;

namespace InstantPayments.Lessons.Operations.Tests;

public class TopologyTests
{

    [Fact, Trait("Pattern", "Microservices Distributed Tracing")]
    public void Two_broker_deliveries_link_back_to_the_publication()
    {
        string parent;
        using (var activity = new Activity("publish").SetIdFormat(ActivityIdFormat.W3C).Start()) parent = activity.Id!;
        using (var first = InstantPaymentTrace.Consume(parent))
        using (var retry = InstantPaymentTrace.Consume(parent))
        {
            Assert.Equal(first.TraceId, retry.TraceId); Assert.Equal(first.ParentSpanId, retry.ParentSpanId);
            Assert.NotEqual(first.SpanId, retry.SpanId);
        }
        using var orphan = new Activity("consume").SetParentId(ActivityTraceId.CreateRandom(), ActivitySpanId.CreateRandom()).Start();
        Assert.DoesNotContain(orphan.TraceId.ToString(), parent);
    }
}
