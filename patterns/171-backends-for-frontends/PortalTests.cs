using InstantPayments.Lessons.Operations.Portal;

namespace InstantPayments.Lessons.Operations.Tests;

public class PortalTests
{
    private static readonly PaymentView Pending = new("p1","accepted",8000,1);

    [Fact, Trait("Pattern", "Backends For Frontends")]
    public void Payer_and_operator_share_the_same_authoritative_payment_status()
    {
        Assert.Equal(InstantPaymentBffs.Payer(Pending).Status,InstantPaymentBffs.Operations(Pending).Status);
        Assert.Equal(1,InstantPaymentBffs.Operations(Pending).Revision);
        var recomputed = Pending.Cents > 0 ? "settled" : "rejected";
        Assert.NotEqual(InstantPaymentBffs.Payer(Pending).Status,recomputed);
    }
}
