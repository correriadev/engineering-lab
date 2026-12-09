using InstantPayments.Lessons.Core.Settlement;
using InstantPayments.Lessons.Core.Policies;

namespace InstantPayments.Lessons.Core.Tests;

public sealed class SettlementTests
{
    private static readonly Change Paid = new("E1", "P1", Phase.Settled, 8000);

    [Fact]
    public async Task EventBasedAsyncCancelsWaitWithoutCancellingPayment()
    {
        var wallet = new Wallet(10000);
        wallet.Reserve(8000);
        var feed = new SettlementFeed();
        using var cancellation = new CancellationTokenSource();
        var noLongerInterested = feed.WaitForAsync("P1", cancellation.Token);
        var otherSubscriber = feed.WaitForAsync("P1", default);
        cancellation.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => noLongerInterested);
        Assert.Equal(8000, wallet.Held);
        feed.Publish(Paid);
        Assert.Equal(Paid, await otherSubscriber);
        wallet.Release(8000); // Incorrectly translate cancellation of interest into cancellation of the payment.
        Assert.Throws<InvalidOperationException>(() => wallet.Confirm(8000));
    }
}
