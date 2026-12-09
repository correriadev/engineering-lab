using InstantPayments.Lessons.Core.Policies;

namespace InstantPayments.Lessons.Core.Tests;

public sealed class SettlementTests
{

    [Fact]
    public void SagaDoesNotCompensateAnUnknownOutcome()
    {
        var wallet = new Wallet(10000);
        wallet.Reserve(8000);
        new SettlementAnswer.Unknown().Apply(wallet, 8000);
        new SettlementAnswer.Confirmed().Apply(wallet, 8000);
        Assert.Equal((2000L, 8000L), (wallet.Available, wallet.Debited));
        var premature = new Wallet(10000);
        premature.Reserve(8000);
        new SettlementAnswer.Rejected().Apply(premature, 8000);
        Assert.Throws<InvalidOperationException>(() => new SettlementAnswer.Confirmed().Apply(premature, 8000));
        Assert.Equal(10000, premature.Available);
    }
}
