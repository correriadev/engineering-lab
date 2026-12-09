using System.Net;
using InstantPayments.Lessons.Operations.Topology;

namespace InstantPayments.Lessons.Operations.Tests;

public class TopologyTests
{
    [Fact, Trait("Pattern", "Ambassador")]
    public void Client_and_egress_proxy_share_attempt_budget()
    {
        int deliveries = 0;
        var proxy = new Ambassador(_ => { deliveries++; return HttpStatusCode.ServiceUnavailable; });
        var budget = new AttemptBudget(2);
        for (int retry = 0; retry < 3; retry++) proxy.Forward("https://partner.test", budget);
        Assert.Equal(2, deliveries);
        deliveries = 0;
        for (int retry = 0; retry < 3; retry++) proxy.Forward("https://partner.test", new(2));
        Assert.Equal(6, deliveries);
    }
}
