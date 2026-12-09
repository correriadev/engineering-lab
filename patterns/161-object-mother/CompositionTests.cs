using InstantPayments.Lessons.Operations.Composition;

namespace InstantPayments.Lessons.Operations.Tests;

public class CompositionTests
{

    [Fact, Trait("Pattern", "Object Mother")]
    public void Two_pending_fixtures_have_independent_balances()
    {
        var a = PaymentFixture.Pending(); var b = PaymentFixture.Pending();
        a.Account.Reserve(8000); Assert.Equal(10000, b.Account.Available);
        var shared = a; Assert.Equal(2000, shared.Account.Available);
        Assert.Equal("reconciling", b.Status);
    }
}
