using InstantPayments.Lessons.Operations.Capacity;
using Xunit.Abstractions;

namespace InstantPayments.Lessons.Operations.Tests;

public class CapacityTests(ITestOutputHelper output)
{

    [Fact, Trait("Pattern", "Retry")]
    public async Task Retry_keeps_identity_across_loss_after_commit()
    {
        var ids = new HashSet<string>();
        int calls = 0;
        Task<int> Commit(string id, CancellationToken token)
        {
            ids.Add(id);
            return ++calls == 1 ? Task.FromException<int>(new IOException()) : Task.FromResult(ids.Count);
        }
        Assert.Equal(1, await PartnerQueries.Retry("P1", 2, Commit));
        Assert.Equal(2, calls);
        ids.Clear(); calls = 0;
        Assert.Equal(2, await PartnerQueries.Retry("P1", 2, (_, token) => Commit(Guid.NewGuid().ToString(), token)));
        using var cancel = new CancellationTokenSource();
        int tries = 0;
        async Task<int> Hanging(string id, CancellationToken token)
        {
            tries++; await Task.Delay(Timeout.InfiniteTimeSpan, token); return 1;
        }
        var inFlight = PartnerQueries.Retry("P1", 3, Hanging, cancel.Token);
        cancel.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => inFlight);
        Assert.Equal(1, tries);
    }
}
