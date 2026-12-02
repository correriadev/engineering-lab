using System.Text.Json;

namespace Pix.Lessons.Core.Settlement;

public enum Phase { Accepted, Pending, Settled, Rejected }
public sealed record TransferCommand(string IntentId, long Cents)
{
    public bool Execute(IDictionary<string, long> effects) => effects.TryAdd(IntentId, Cents);
}
public sealed record Change(string EventId, string PaymentId, Phase Phase, long Cents);
public sealed class PaymentState
{
    public Phase Current { get; private set; } = Phase.Accepted;
    public void Accept(Phase next)
    {
        if (Current is Phase.Settled or Phase.Rejected) return;
        if (next != Phase.Accepted) Current = next;
    }
}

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

// The remote lookup returns null only for an authoritative "not found"; a lost
// query response raises TimeoutException. The payment ID is stable across sends.
public sealed class SettlementCoordinator(
    IDictionary<string, Phase> checkpoints,
    Action<string> send,
    Func<string, Phase?> lookup)
{
    public Phase Run(string id)
    {
        var resuming = checkpoints.TryGetValue(id, out var phase);
        if (phase is Phase.Settled or Phase.Rejected) return phase;
        checkpoints[id] = Phase.Pending;
        try
        {
            if (resuming && lookup(id) is { } known)
                return checkpoints[id] = known;
            send(id);
            return checkpoints[id] = lookup(id) ?? Phase.Pending;
        }
        catch (TimeoutException)
        {
            return Phase.Pending;
        }
    }
}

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

public sealed class PixMediator(Func<string, long, bool> reserve, Func<string, long> available)
{
    public bool Handle(Reserve command) => reserve(command.Account, command.Cents);
    public long Handle(Balance query) => available(query.Account);
}
public sealed record Reserve(string Account, long Cents);
public sealed record Balance(string Account);
public sealed class PaymentDraft
{
    public sealed record Snapshot(string To, long Cents);
    public string To { get; set; } = "";
    public long Cents { get; set; }
    public Snapshot Save() => new(To, Cents);
    public void Restore(Snapshot previous) { To = previous.To; Cents = previous.Cents; }
}

public sealed class LocalObservers
{
    private readonly List<Action<Change>> subscribers = [];
    public void Add(Action<Change> handler) => subscribers.Add(handler);
    public IReadOnlyList<Exception> Emit(Change e)
    {
        List<Exception> errors = [];
        foreach (var handler in subscribers)
        {
            try { handler(e); }
            catch (Exception failure) { errors.Add(failure); }
        }
        return errors;
    }
}

public static class Envelope
{
    public static Change Read(string json)
    {
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        var v = root.GetProperty("v").GetInt32();
        var id = v switch
        {
            1 => root.GetProperty("id").GetString(),
            2 => root.GetProperty("eventId").GetString(),
            _ => throw new InvalidDataException("Unsupported envelope version")
        };
        if (string.IsNullOrWhiteSpace(id)) throw new InvalidDataException("Missing event identity");
        return new(id, root.GetProperty("payment").GetString()!, Phase.Settled, root.GetProperty("cents").GetInt64());
    }
}

public abstract record ExportItem
{
    public sealed record Payment(string Id) : ExportItem;
    public sealed record Stop : ExportItem;
}
public sealed class ExportWorker
{
    private readonly Queue<ExportItem> items = [];
    private bool closing;
    public bool Submit(string id)
    {
        if (closing) return false;
        items.Enqueue(new ExportItem.Payment(id));
        return true;
    }
    public void Close()
    {
        if (closing) return;
        closing = true;
        items.Enqueue(new ExportItem.Stop());
    }
    public IEnumerable<string> Drain()
    {
        while (items.TryDequeue(out var item))
        {
            if (item is ExportItem.Stop) yield break;
            yield return ((ExportItem.Payment)item).Id;
        }
    }
}
