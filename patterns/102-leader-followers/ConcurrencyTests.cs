using InstantPayments.Lessons.Operations.Concurrency;

namespace InstantPayments.Lessons.Operations.Tests;

public class ConcurrencyTests
{
    private static TaskCompletionSource Signal() => new(TaskCreationOptions.RunContinuationsAsynchronously);

    [Fact, Trait("Pattern", "Leader-Followers")]
    public async Task Next_follower_can_accept_while_previous_leader_processes()
    {
        var pool = new LeaderFollowers(); var release = Signal(); int completed = 0;
        pool.Offer(() => release.Task); pool.Offer(() => { completed++; return Task.CompletedTask; });
        var first = pool.ServeNext();
        Assert.True(await pool.ServeNext()); Assert.Equal(1, completed);
        release.SetResult(); Assert.True(await first);
        using var heldDuringWork = new SemaphoreSlim(1); Assert.True(heldDuringWork.Wait(0));
        Assert.False(heldDuringWork.Wait(0));
    }
}
