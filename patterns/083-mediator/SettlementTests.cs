using Pix.Lessons.Core.Settlement;
using Pix.Lessons.Core.Policies;

namespace Pix.Lessons.Core.Tests;

public sealed class SettlementTests
{

    [Fact]
    public void MediatorRoutesMoneyRulesToWallet()
    {
        var wallet = new Wallet(10000);
        var mediator = new PixMediator((_, c) => { wallet.Reserve(c); return true; }, _ => wallet.Available);
        Assert.True(mediator.Handle(new Reserve("A", 8000)));
        Assert.Equal(2000, mediator.Handle(new Balance("A")));
        Assert.Throws<InvalidOperationException>(() => mediator.Handle(new Reserve("A", 3000)));
        long mediatorOwnedBalance = 10000;
        mediatorOwnedBalance -= 3000; // Duplicated financial rules in a separate mediator diverge.
        Assert.NotEqual(wallet.Available, mediatorOwnedBalance);
    }
}
