using Pix.Lessons.Core.Settlement;
using Pix.Lessons.Core.Policies;

namespace Pix.Lessons.Core.Tests;

public sealed class SettlementTests
{
    private static readonly Change Paid = new("E1", "P1", Phase.Settled, 8000);

    [Fact]
    public void CqrsDoesNotAuthorizeFromLaggingProjection()
    {
        var wallet = new Wallet(10000);
        var view = new LedgerReadModel(10000);
        wallet.Reserve(8000);
        wallet.Confirm(8000);
        Assert.True(view.Available >= 5000);
        Assert.Throws<InvalidOperationException>(() => wallet.Reserve(5000));
        view.On(Paid);
        Assert.Equal(wallet.Available, view.Available);
    }
}
