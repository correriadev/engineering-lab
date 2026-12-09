using InstantPayments.Lessons.Operations.Composition;

namespace InstantPayments.Lessons.Operations.Tests;

public class CompositionTests
{
    private static Accounts Seed()
    {
        var accounts = new Accounts(); accounts.Seed("A", 10000); return accounts;
    }

    [Fact, Trait("Pattern", "Service Locator")]
    public void Missing_runtime_registration_surfaces_during_resolution()
    {
        var locator = new Locator();
        Assert.Throws<KeyNotFoundException>(() => locator.Resolve<IBalances>());
        var accounts = Seed(); locator.Register<IBalances>(accounts);
        Assert.Same(accounts, locator.Resolve<IBalances>());
        Assert.Equal(2000, new ReserveFunds(accounts, () => 0).For("A",8000).Left);
    }
}
