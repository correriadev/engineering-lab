using InstantPayments.Lessons.Core.Contracts;

namespace InstantPayments.Lessons.Core.Tests;

public class ParticipantTests
{
    private static readonly CallContext Context = new("trace-a", DateTimeOffset.UnixEpoch.AddMinutes(1));

    [Fact]
    public void DynamicProxyPreservesCancellationAndObservesCall()
    {
        var seen = new List<string>();
        var wrapped = TracingProxy.Wrap(new StatusStub(_ => Outcome.Settled), seen.Add);
        var cancelled = new CancellationToken(canceled: true);
        Assert.Throws<OperationCanceledException>(() => wrapped.Lookup("E1", Context, cancelled));
        Assert.Equal(nameof(IStatusPort.Lookup), Assert.Single(seen));
        static Outcome Suppress(Func<Outcome> handler)
        {
            try { return handler(); } catch (OperationCanceledException) { return Outcome.Settled; }
        }
        Assert.Equal(Outcome.Settled, Suppress(() => wrapped.Lookup("E1", Context, cancelled)));
    }
}
