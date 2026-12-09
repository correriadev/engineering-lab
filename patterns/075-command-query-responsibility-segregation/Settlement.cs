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
