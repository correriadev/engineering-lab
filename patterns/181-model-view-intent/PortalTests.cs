using InstantPayments.Lessons.Operations.Portal;

namespace InstantPayments.Lessons.Operations.Tests;

public class PortalTests
{
    private static readonly PaymentView Pending = new("p1","accepted",8000,1);
    private static readonly PaymentView Settled = Pending with { Status = "settled",Version = 2 };

    [Fact, Trait("Pattern", "Model-View-Intent (MVI)")]
    public void Older_reload_cannot_replace_newer_confirmation()
    {
        var page = new ReloadIntent(); int first = page.Request(); int second = page.Request();
        page.Received(second,Settled); page.Received(first,Pending);
        Assert.Equal(Settled,page.Current);
        var arrivals = new[] { Settled, Pending }; Assert.Equal(Pending,arrivals.Last());
    }
}
