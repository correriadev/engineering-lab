using Pix.Lessons.Operations.Portal;

namespace Pix.Lessons.Operations.Tests;

public class PortalTests
{
    private static readonly PaymentView Pending = new("p1","accepted",8000,1);

    [Fact, Trait("Pattern", "Backends For Frontends")]
    public void Payer_and_operator_share_the_same_authoritative_payment_status()
    {
        Assert.Equal(PixBffs.Payer(Pending).Status,PixBffs.Operations(Pending).Status);
        Assert.Equal(1,PixBffs.Operations(Pending).Revision);
        var recomputed = Pending.Cents > 0 ? "settled" : "rejected";
        Assert.NotEqual(PixBffs.Payer(Pending).Status,recomputed);
    }
}
