using InstantPayments.Lessons.Operations.Composition;

namespace InstantPayments.Lessons.Operations.Tests;

public class CompositionTests
{
    private static Accounts Seed()
    {
        var accounts = new Accounts(); accounts.Seed("A", 10000); return accounts;
    }

    [Fact, Trait("Pattern", "Monolithic Architecture")]
    public void Modules_in_one_host_share_an_authoritative_balance_through_its_owner()
    {
        var accounts = Seed(); var screen = new ReceiptPage(new StatementLayer(accounts));
        new PaymentService(accounts).Initiate("p", "A", 8000);
        Assert.Equal("2000", screen.Display("A"));
        // A module writing a shared table on its own bypasses the reservation invariant.
        var sharedTable = new Dictionary<string,long> { ["A"] = accounts.For("A").Available };
        void ForceReserve(string account,long amount) => sharedTable[account] -= amount;
        ForceReserve("A", 8000);
        Assert.Equal(-6000,sharedTable["A"]);
        Assert.Throws<InvalidOperationException>(() => accounts.For("A").Reserve(8000));
    }
}
