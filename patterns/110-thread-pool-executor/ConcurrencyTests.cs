using InstantPayments.Lessons.Operations.Concurrency;

namespace InstantPayments.Lessons.Operations.Tests;

public class ConcurrencyTests
{
    private static TaskCompletionSource Signal() => new(TaskCreationOptions.RunContinuationsAsynchronously);

    [Fact, Trait("Pattern", "Thread-Pool Executor")]
    public async Task Queued_exports_do_not_acquire_every_slot()
    {
        var executor = new BoundedExecutor(2); var release = Signal(); int active = 0;
        async Task Job() { Interlocked.Increment(ref active); await release.Task; }
        var bounded = Enumerable.Range(0, 8).Select(_ => executor.Run(Job)).ToArray();
        Assert.Equal(2, active); release.SetResult(); await Task.WhenAll(bounded);
        release = Signal(); active = 0; var unbounded = Enumerable.Range(0, 8).Select(_ => Job()).ToArray();
        Assert.Equal(8, active); release.SetResult(); await Task.WhenAll(unbounded);
    }
}
