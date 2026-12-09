using InstantPayments.Lessons.Operations.Composition;

namespace InstantPayments.Lessons.Operations.Tests;

public class CompositionTests
{

    [Fact, Trait("Pattern", "Subclass Sandbox")]
    public void Simulated_partner_can_emit_outcomes_without_access_to_psp_ledger()
    {
        var account = new Balance(10000); var partner = new ThresholdBehavior(8000);
        partner.Process(8000); partner.Process(8001); Assert.Equal(new[] { "settled","rejected" },partner.Responses);
        Assert.Equal(10000,account.Available);
        void LeakyBehavior(Balance remote) => remote.Reserve(8000);
        LeakyBehavior(account); Assert.Equal(2000,account.Available);
    }
}
