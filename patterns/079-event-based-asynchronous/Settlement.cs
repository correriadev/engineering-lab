namespace InstantPayments.Lessons.Core.Settlement;

public enum Phase { Accepted, Pending, Settled, Rejected }
public sealed record Change(string EventId, string PaymentId, Phase Phase, long Cents);

public sealed class SettlementFeed
{
    public event Action<Change>? Arrived;
    public void Publish(Change e) => Arrived?.Invoke(e);

    public async Task<Change> WaitForAsync(string id, CancellationToken cancellationToken)
    {
        var completion = new TaskCompletionSource<Change>(TaskCreationOptions.RunContinuationsAsynchronously);
        void Handler(Change e) { if (e.PaymentId == id) completion.TrySetResult(e); }
        Arrived += Handler;
        try
        {
            return await completion.Task.WaitAsync(cancellationToken);
        }
        finally { Arrived -= Handler; }
    }
}
