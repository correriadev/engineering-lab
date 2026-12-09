namespace InstantPayments.Lessons.Core.Settlement;

public enum Phase { Accepted, Pending, Settled, Rejected }
public sealed record Change(string EventId, string PaymentId, Phase Phase, long Cents);

public sealed class StatusQueue(int capacity)
{
    private readonly Queue<Change> entries = [];
    public bool Offer(Change entry)
    {
        if (entries.Count == capacity) return false;
        entries.Enqueue(entry);
        return true;
    }
    public bool Take(out Change? entry) => entries.TryDequeue(out entry);
}
