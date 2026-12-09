namespace InstantPayments.Lessons.Core.Settlement;

public enum Phase { Accepted, Pending, Settled, Rejected }
public sealed record Change(string EventId, string PaymentId, Phase Phase, long Cents);

public sealed class Subscription(Action unsubscribe) : IDisposable
{
    private Action? dispose = unsubscribe;
    public void Dispose() => Interlocked.Exchange(ref dispose, null)?.Invoke();
}

public sealed class EventAggregator
{
    private readonly Dictionary<Type, List<Delegate>> subscriptions = [];
    public IDisposable Listen<T>(Action<T> listener)
    {
        if (!subscriptions.TryGetValue(typeof(T), out var listeners)) subscriptions.Add(typeof(T), listeners = []);
        listeners.Add(listener);
        return new Subscription(() => listeners.Remove(listener));
    }
    public void Notify<T>(T e)
    {
        if (subscriptions.TryGetValue(typeof(T), out var listeners))
            foreach (var listener in listeners.ToArray()) ((Action<T>)listener)(e);
    }
}
