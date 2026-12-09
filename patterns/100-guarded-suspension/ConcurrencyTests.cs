using System.Threading.Channels;

namespace InstantPayments.Lessons.Operations.Tests;

public class ConcurrencyTests
{

    [Fact, Trait("Pattern", "Guarded Suspension")]
    public async Task Waiting_reader_does_not_hold_the_account_lock_and_can_cancel()
    {
        var queue = Channel.CreateBounded<int>(1); using var cancel = new CancellationTokenSource();
        using var accountLock = new SemaphoreSlim(1);
        var waiter = queue.Reader.ReadAsync(cancel.Token);
        Assert.True(accountLock.Wait(0));
        var unsafeAcquireWhileWaiting = accountLock.Wait(0); Assert.False(unsafeAcquireWhileWaiting);
        accountLock.Release(); cancel.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(async () => await waiter);
    }
}
