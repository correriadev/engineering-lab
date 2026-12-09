using InstantPayments.Lessons.Core.Policies;

namespace InstantPayments.Lessons.Core.Tests;

public class PolicyTests
{

    [Fact]
    public void SpecialCaseLeavesUncertainOutcomeReserved()
    {
        var wallet = new Wallet(10000);
        wallet.Reserve(8000);
        new SettlementAnswer.Unknown().Apply(wallet, 8000);
        Assert.Equal(2000, wallet.Available);
        SettlementAnswer? response = null;
        (response ?? new SettlementAnswer.Rejected()).Apply(wallet, 8000);
        Assert.Equal(10000, wallet.Available);
    }
}
