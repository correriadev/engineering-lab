using System.Threading.Channels;

namespace Pix.Lessons.Operations.Capacity;

public sealed class ReceiptBacklog(int capacity)
{
    private readonly Channel<int> queue = Channel.CreateBounded<int>(capacity);
    public ValueTask AddAsync(int id, CancellationToken cancel = default) => queue.Writer.WriteAsync(id, cancel);
    public ValueTask<int> TakeAsync(CancellationToken cancel = default) => queue.Reader.ReadAsync(cancel);
    public bool TryAdmit(int id) => queue.Writer.TryWrite(id);
}

public sealed class Bulkheads
{
    public SemaphoreSlim Payments { get; } = new(1);
    public SemaphoreSlim Exports { get; } = new(1);
}

// Single caller per instance in this exercise. A second simultaneous half-open probe
// loses TryEnter rather than opening another connection.
public sealed class PartnerCircuit(Func<long> now, long cooldown)
{
    private readonly object gate = new();
    private long? failedAt;
    private bool probing;
    public T Query<T>(Func<T> lookup)
    {
        bool probe;
        lock (gate)
        {
            probe = failedAt.HasValue;
            if (probe && (probing || now() - failedAt!.Value < cooldown))
                throw new InvalidOperationException("circuit-open");
            if (probe) probing = true;
        }
        try
        {
            var result = lookup();
            if (probe) lock (gate) { failedAt = null; }
            return result;
        }
        catch (IOException) { lock (gate) { failedAt = now(); } throw; }
        finally { if (probe) lock (gate) { probing = false; } }
    }
}

public sealed record Observation(string Status, long Tick, string Source);
public static class PartnerQueries
{
    public static Observation WithFallback(Func<Observation> live, Observation last)
    {
        try { return live(); }
        catch (IOException) { return last with { Source = "cache" }; }
    }
    public static async Task<(long Subtotal, string[] Missing)> Gather(
        IReadOnlyDictionary<string, Func<Task<long>>> sources)
    {
        var probes = sources.Select(async source =>
        {
            try { return (source.Key, (long?)await source.Value()); }
            catch (IOException) { return (source.Key, null); }
        });
        var results = await Task.WhenAll(probes);
        return (results.Sum(r => r.Item2 ?? 0), results.Where(r => r.Item2 is null).Select(r => r.Key).ToArray());
    }
    public static async Task<T> Retry<T>(string id, int maxAttempts, Func<string, Task<T>> operation,
        CancellationToken deadline = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxAttempts);
        for (int attempt = 1; ; attempt++)
        {
            deadline.ThrowIfCancellationRequested();
            try { return await operation(id); }
            catch (IOException) when (attempt < maxAttempts) { }
        }
    }
}

// A single-writer teaching spool. One pending file per accepted receipt, retained across restarts.
public sealed class ReceiptSpool
{
    private readonly string directory;
    public ReceiptSpool(string directory) { this.directory = directory; Directory.CreateDirectory(directory); }
    public void Add(Guid id)
    {
        var pending = Path.Combine(directory, id + ".pending");
        using var file = new FileStream(pending, FileMode.OpenOrCreate, FileAccess.Write);
        file.Flush(true);
    }
    public Guid[] Pending() => Directory.GetFiles(directory, "*.pending")
        .Select(f => Guid.Parse(Path.GetFileNameWithoutExtension(f))).ToArray();
    public void Ack(Guid id) => File.Delete(Path.Combine(directory, id + ".pending"));
}

public sealed class PerClientWindow(int limit, long width)
{
    private readonly Dictionary<string, (long Window, int Count)> windows = [];
    public bool Allow(string client, long tick)
    {
        var window = tick / width;
        var previous = windows.GetValueOrDefault(client);
        int used = previous.Window == window ? previous.Count : 0;
        if (used >= limit) return false;
        windows[client] = (window, used + 1);
        return true;
    }
}

public sealed class ExportPacer(int perTick)
{
    private readonly Queue<Action> exports = new();
    public void Submit(Action action) => exports.Enqueue(action);
    public void Tick()
    {
        for (int i = 0; i < perTick && exports.TryDequeue(out var item); i++) item();
    }
}
