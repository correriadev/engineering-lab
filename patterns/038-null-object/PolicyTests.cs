using InstantPayments.Lessons.Core.Policies;

namespace InstantPayments.Lessons.Core.Tests;

public class PolicyTests
{

    [Fact]
    public void NullObjectIsSafeForOptionalNoticeOnly()
    {
        var wallet = new Wallet(10000);
        wallet.Reserve(8000);
        INotice notices = new NoNotice();
        notices.Send("P1");
        Assert.Equal(8000, wallet.Held);
        SettlementAnswer bogusFallback = new SettlementAnswer.Confirmed();
        bogusFallback.Apply(wallet, 8000);
        Assert.Equal(8000, wallet.Debited);
    }
}
