using InstantPayments.Lessons.Operations.Composition;

namespace InstantPayments.Lessons.Operations.Tests;

public class CompositionTests
{
    private static Accounts Seed()
    {
        var accounts = new Accounts(); accounts.Seed("A", 10000); return accounts;
    }

    [Fact, Trait("Pattern", "Dependency Injection")]
    public void Clock_and_balance_source_are_configurable_for_replay()
    {
        var service = new ReserveFunds(Seed(), () => 7);
        Assert.Equal((2000L, 7L), service.For("A", 8000));
        var hardwired = new ReserveFunds(new Accounts(), () => DateTime.UtcNow.Ticks);
        Assert.Throws<KeyNotFoundException>(() => hardwired.For("A", 8000));
    }
}
