namespace InstantPayments.Lessons.Core.Settlement;

public enum Phase { Accepted, Pending, Settled, Rejected }
public sealed record Change(string EventId, string PaymentId, Phase Phase, long Cents);

public sealed class ReconciliationBus
{
    private readonly Dictionary<string, Action<Change>> readers = [];
    public IDisposable Subscribe(string consumer, Action<Change> read)
    {
        readers.Add(consumer, read);
        return new Subscription(() => readers.Remove(consumer));
    }
    public IReadOnlyList<string> Publish(Change message)
    {
        var delivered = new List<string>();
        foreach (var (name, read) in readers.ToArray())
        {
            read(message);
            delivered.Add(name);
        }
        return delivered;
    }
}

public sealed class Subscription(Action unsubscribe) : IDisposable
{
    private Action? dispose = unsubscribe;
    public void Dispose() => Interlocked.Exchange(ref dispose, null)?.Invoke();
}
