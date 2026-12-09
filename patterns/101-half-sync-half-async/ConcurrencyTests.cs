using InstantPayments.Lessons.Operations.Concurrency;

namespace InstantPayments.Lessons.Operations.Tests;

public class ConcurrencyTests
{
    private static TaskCompletionSource Signal() => new(TaskCreationOptions.RunContinuationsAsynchronously);

    [Fact, Trait("Pattern", "Half-Sync/Half-Async")]
    public async Task Only_admitted_work_opens_a_transaction()
    {
        var executor = new BoundedExecutor(1); var finish = Signal(); int opened = 0;
        var first = executor.Run(async () => { opened++; await finish.Task; });
        var queued = executor.Run(() => { opened++; return Task.CompletedTask; });
        Assert.Equal(1, opened); finish.SetResult(); await Task.WhenAll(first, queued); Assert.Equal(2, opened);
        int earlyTransactions = 0;
        var admissions = new Queue<Action>();
        foreach (var _ in Enumerable.Range(0, 2)) { earlyTransactions++; admissions.Enqueue(() => earlyTransactions--); }
        Assert.Equal(2, earlyTransactions);
    }
}
