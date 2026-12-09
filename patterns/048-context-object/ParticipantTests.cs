using InstantPayments.Lessons.Core.Contracts;

namespace InstantPayments.Lessons.Core.Tests;

public class ParticipantTests
{
    private static readonly CallContext Context = new("trace-a", DateTimeOffset.UnixEpoch.AddMinutes(1));

    [Fact]
    public async Task ContextObjectPreservesInterleavedRequests()
    {
        var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var shared = Context;
        async Task<(string PerCall, string Shared)> Observe(CallContext own)
        {
            shared = own;
            await gate.Task;
            return (own.CorrelationId, shared.CorrelationId);
        }
        var earlier = Observe(Context);
        var later = Observe(Context with { CorrelationId = "trace-b" });
        gate.SetResult();
        Assert.Equal(("trace-a", "trace-b"), await earlier);
        Assert.Equal(("trace-b", "trace-b"), await later);
    }
}
