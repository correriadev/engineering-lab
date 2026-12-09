using InstantPayments.Lessons.Operations.Portal;

namespace InstantPayments.Lessons.Operations.Tests;

public class PortalTests
{
    private static readonly PaymentView Pending = new("p1","accepted",8000,1);
    private static readonly PaymentView Settled = Pending with { Status = "settled",Version = 2 };
    private static string Offline() => throw new IOException();

    [Fact, Trait("Pattern", "Composite View")]
    public void Receipt_survives_timeline_failure_as_a_distinct_section()
    {
        var card = Sections.Compose(("receipt",() => Settled.Status),("timeline",Offline));
        Assert.Equal("settled",card[0].Value); Assert.Null(card[1].Value);
        Assert.Throws<IOException>(() => string.Join('/', Settled.Status, Offline()));
    }
}
