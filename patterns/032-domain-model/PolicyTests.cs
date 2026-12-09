using InstantPayments.Lessons.Core.Policies;

namespace InstantPayments.Lessons.Core.Tests;

public class PolicyTests
{

    [Fact]
    public void DomainModelProtectsReservationsFromDoubleRelease()
    {
        var wallet = new Wallet(10000);
        wallet.Reserve(8000);
        wallet.Confirm(6000);
        wallet.Release(2000);
        Assert.Throws<InvalidOperationException>(() => wallet.Release(2000));
        Assert.Equal((4000L, 0L, 6000L), (wallet.Available, wallet.Held, wallet.Debited));
        var open = new Dictionary<string, long> { ["available"] = 4000, ["debited"] = 6000 };
        open["available"] += 2000;
        Assert.Equal(12000, open.Values.Sum());
    }
}
