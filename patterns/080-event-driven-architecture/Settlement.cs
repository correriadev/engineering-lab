namespace InstantPayments.Lessons.Core.Settlement;

public enum Phase { Accepted, Pending, Settled, Rejected }
public sealed record Change(string EventId, string PaymentId, Phase Phase, long Cents);

public sealed class LedgerReadModel(long initial)
{
    private readonly HashSet<string> applied = [];
    public long Available { get; private set; } = initial;
    public void On(Change e)
    {
        if (e.Phase == Phase.Settled && applied.Add(e.PaymentId))
            Available -= e.Cents;
    }
    public static LedgerReadModel Replay(long initial, IEnumerable<Change> events)
    {
        var projection = new LedgerReadModel(initial);
        foreach (var e in events) projection.On(e);
        return projection;
    }
}

public sealed class Topic
{
    private readonly List<Queue<Change>> subscriptions = [];
    public Queue<Change> Subscribe()
    {
        var queue = new Queue<Change>();
        subscriptions.Add(queue);
        return queue;
    }
    public void Publish(Change e)
    {
        foreach (var queue in subscriptions) queue.Enqueue(e);
    }
}
