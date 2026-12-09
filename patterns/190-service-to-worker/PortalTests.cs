using InstantPayments.Lessons.Operations.Portal;

namespace InstantPayments.Lessons.Operations.Tests;

public class PortalTests
{
    private static readonly PaymentView Pending = new("p1","accepted",8000,1);
    private static readonly PaymentView Settled = Pending with { Status = "settled",Version = 2 };

    [Fact, Trait("Pattern", "Service to Worker")]
    public void Rendering_again_cannot_reissue_payment()
    {
        int queries = 0, debits = 0;
        var pipeline = new PortalDispatcher(_ => { queries++; return Settled; },view => view.Status);
        Assert.Equal("settled",pipeline.Receipt("p")); Assert.Equal("settled",pipeline.Receipt("p")); Assert.Equal(2,queries);
        var sideEffectView = new PortalDispatcher(_ => Settled,v => { debits++; return v.Status; });
        sideEffectView.Receipt("p"); sideEffectView.Receipt("p"); Assert.Equal(2,debits);
    }
}
