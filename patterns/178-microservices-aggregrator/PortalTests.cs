using InstantPayments.Lessons.Operations.Portal;

namespace InstantPayments.Lessons.Operations.Tests;

public class PortalTests
{
    private static readonly PaymentView Pending = new("p1","accepted",8000,1);
    private static readonly PaymentView Settled = Pending with { Status = "settled",Version = 2 };
    private static string Offline() => throw new IOException();

    [Fact, Trait("Pattern", "Microservices Aggregator")]
    public void Aggregating_a_failed_notice_does_not_reclassify_the_payment()
    {
        var bundle = Sections.Compose(("payment",() => Settled.Status),("notice",Offline));
        Assert.Equal("settled",bundle.Single(s => s.Name == "payment").Value);
        Assert.Null(bundle.Single(s => s.Name == "notice").Value);
        string unsafeState; try { Offline(); unsafeState = Settled.Status; } catch (IOException) { unsafeState = "rejected"; }
        Assert.NotEqual(Settled.Status,unsafeState);
    }
}
