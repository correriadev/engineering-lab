using InstantPayments.Lessons.Operations.Composition;

namespace InstantPayments.Lessons.Operations.Tests;

public class CompositionTests
{
    private static Accounts Seed()
    {
        var accounts = new Accounts(); accounts.Seed("A", 10000); return accounts;
    }

    [Fact, Trait("Pattern", "Layered Architecture")]
    public void Presentation_obtains_available_balance_via_read_only_service()
    {
        var store = Seed(); var page = new ReceiptPage(new StatementLayer(store));
        Assert.Equal("10000", page.Display("A"));
        void RenderThroughTable() => store.For("A").Reserve(100);
        RenderThroughTable(); Assert.Equal("9900", page.Display("A"));
    }
}
