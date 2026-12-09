using InstantPayments.Lessons.Operations.Composition;

namespace InstantPayments.Lessons.Operations.Tests;

public class CompositionTests
{
    private static Accounts Seed()
    {
        var accounts = new Accounts(); accounts.Seed("A", 10000); return accounts;
    }

    [Fact, Trait("Pattern", "Service Layer")]
    public void Initiation_enforces_immutable_intent_and_lookup_has_no_money_effect()
    {
        var accounts = Seed(); var api = new PaymentService(accounts); api.Initiate("k","A",8000);
        Assert.Throws<InvalidOperationException>(() => api.Initiate("k","A",50));
        var query = new StatementLayer(accounts); Assert.Equal(2000, query.Available("A"));
        long UnsafeQuery() { accounts.For("A").Reserve(50); return query.Available("A"); }
        Assert.Equal(1950, UnsafeQuery());
    }
}
