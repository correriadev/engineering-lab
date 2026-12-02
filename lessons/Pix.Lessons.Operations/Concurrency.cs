using System.Collections.Concurrent;
using System.Threading.Channels;

namespace Pix.Lessons.Operations.Concurrency;

public sealed class AccountMailbox : IAsyncDisposable
{
    private readonly Channel<Func<ValueTask>> inbox = Channel.CreateUnbounded<Func<ValueTask>>(
        new UnboundedChannelOptions { SingleReader = true });
    private readonly Task reader;
    public AccountMailbox() => reader = RunAsync();
    public ValueTask Post(Func<ValueTask> command) => inbox.Writer.WriteAsync(command);
    private async Task RunAsync()
    {
        await foreach (var command in inbox.Reader.ReadAllAsync()) await command();
    }
    public async ValueTask DisposeAsync() { inbox.Writer.Complete(); await reader; }
}

// A single account actor owns this journal. Each accepted command is durable before the reply.
// A new actor can recover by replay. The actor serializes access; this file is not a cross-process lock.
public sealed class JournalAccount(string path, long initial)
{
    public long Available => initial - (File.Exists(path)
        ? File.ReadLines(path).Select(long.Parse).Sum() : 0);
    public void Reserve(long amount)
    {
        if (amount <= 0 || amount > Available) throw new InvalidOperationException("balance");
        using var stream = new FileStream(path, FileMode.Append, FileAccess.Write);
        using var writer = new StreamWriter(stream);
        writer.WriteLine(amount); writer.Flush(); stream.Flush(true);
    }
}

public sealed class BatchAdmissions
{
    private readonly ConcurrentDictionary<string, byte> running = new();
    public bool Start(string id) => running.TryAdd(id, 0);
    public void Finish(string id) => running.TryRemove(id, out _);
}
public sealed class Codebook
{
    private Dictionary<int, string>? cached;
    private readonly object gate = new();
    public IReadOnlyDictionary<int, string> Load(Func<Dictionary<int, string>> factory)
    {
        var ready = Volatile.Read(ref cached);
        if (ready != null) return ready;
        lock (gate)
        {
            if (cached == null) Volatile.Write(ref cached, factory());
            return cached;
        }
    }
}
public static class ParallelClose
{
    public static async Task<long> Total(string[] lines, int chunkSize) =>
        (await Task.WhenAll(lines.Chunk(chunkSize)
            .Select(chunk => Task.Run(() => chunk.Sum(line => long.Parse(line)))))).Sum();
}
public sealed class BoundedExecutor(int slots)
{
    private readonly SemaphoreSlim available = new(slots);
    public async Task Run(Func<Task> action)
    {
        await available.WaitAsync();
        try { await action(); }
        finally { available.Release(); }
    }
}

// The dispatch lock protects acceptance of the work, not the work itself.
public sealed class LeaderFollowers
{
    private readonly SemaphoreSlim leadership = new(1);
    private readonly ConcurrentQueue<Func<Task>> jobs = new();
    public void Offer(Func<Task> job) => jobs.Enqueue(job);
    public async Task<bool> ServeNext()
    {
        Func<Task>? job;
        await leadership.WaitAsync();
        try { jobs.TryDequeue(out job); }
        finally { leadership.Release(); }
        if (job == null) return false;
        await job();
        return true;
    }
}
public sealed class LockedAccount(long balance)
{
    private readonly object gate = new();
    public bool Reserve(long amount)
    {
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
        lock (gate)
        {
            if (balance < amount) return false;
            balance -= amount; return true;
        }
    }
}
public sealed class Partitions(IEnumerable<int> ids)
{
    private readonly Queue<int> pending = new(ids);
    private readonly Dictionary<string, int> assigned = new();
    public int? Assign(string worker)
    {
        if (assigned.ContainsKey(worker) || !pending.TryDequeue(out int id)) return null;
        assigned.Add(worker, id); return id;
    }
    public void Lost(string worker) { if (assigned.Remove(worker, out var id)) pending.Enqueue(id); }
    public void Done(string worker) => assigned.Remove(worker);
}
public sealed class PageMonitor
{
    private readonly Queue<int> pages = new();
    private readonly object gate = new();
    public void Add(int page) { lock (gate) { pages.Enqueue(page); Monitor.PulseAll(gate); } }
    public bool Get(out int page, TimeSpan timeout)
    {
        var timer = System.Diagnostics.Stopwatch.StartNew();
        lock (gate)
        {
            while (pages.Count == 0)
            {
                var remaining = timeout - timer.Elapsed;
                if (remaining <= TimeSpan.Zero) { page = default; return false; }
                Monitor.Wait(gate, remaining);
            }
            page = pages.Dequeue();
            return true;
        }
    }
}
public sealed class ExportBuffers
{
    private readonly ConcurrentBag<byte[]> pool = new();
    public byte[] Rent() => pool.TryTake(out var buffer) ? buffer : new byte[256];
    public void Return(byte[] buffer) { Array.Clear(buffer); pool.Add(buffer); }
}
public static class AsyncStatus
{
    public static async Task<string> Query(Func<CancellationToken, Task<string>> api, CancellationToken token) =>
        await api(token);
    public static Task<string> FromCallback(Action<Action<string>, Action<Exception>, Action> subscribe)
    {
        var result = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
        subscribe(status => result.TrySetResult(status), error => result.TrySetException(error),
            () => result.TrySetCanceled());
        return result.Task;
    }
}
public static class Reactor
{
    public static Task Dispatch(IEnumerable<Func<Task>> events) =>
        Task.WhenAll(events.Select(next => next()));
}
