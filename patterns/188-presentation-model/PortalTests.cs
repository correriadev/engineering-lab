using InstantPayments.Lessons.Operations.Portal;

namespace InstantPayments.Lessons.Operations.Tests;

public class PortalTests
{
    private static readonly PaymentView Pending = new("p1","accepted",8000,1);
    private static readonly PaymentView Settled = Pending with { Status = "settled",Version = 2 };

    [Fact, Trait("Pattern", "Presentation Model")]
    public void Local_acceptance_and_confirmation_have_different_customer_text()
    {
        Assert.Equal(new TrackingText("Awaiting confirmation",5),TrackingText.From(Pending,5));
        Assert.Equal(new TrackingText("Payment confirmed",7),TrackingText.From(Settled,7));
        var unsafeText = !string.IsNullOrEmpty(Pending.Id) ? "Payment confirmed" : "";
        Assert.NotEqual(TrackingText.From(Pending,5).Label,unsafeText);
    }
}
