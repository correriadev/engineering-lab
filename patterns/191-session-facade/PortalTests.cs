using InstantPayments.Lessons.Operations.Portal;

namespace InstantPayments.Lessons.Operations.Tests;

public class PortalTests
{
    private static readonly PaymentView Pending = new("p1","accepted",8000,1);
    private static readonly PaymentView Settled = Pending with { Status = "settled",Version = 2 };

    [Fact, Trait("Pattern", "Session Facade")]
    public void Support_read_returns_a_detached_bundle_to_the_operator()
    {
        int reads = 0; var facade = new SupportFacade(_ => { reads++; return Settled; },_ => { reads++; return null; });
        var snapshot = facade.Open("p1"); Assert.Equal(2,reads); Assert.Equal("settled",snapshot.Payment.Status); Assert.Null(snapshot.Notice);
        using var sharedTransaction = new SemaphoreSlim(1);
        Assert.True(sharedTransaction.Wait(0)); Assert.False(sharedTransaction.Wait(0));
    }
}
