using System.Diagnostics;
using System.Net;
using System.Security.Cryptography;
using System.Text;

namespace Pix.Lessons.Operations.Topology;

public sealed class AttemptBudget(int maximum)
{
    private int remaining = maximum;
    public bool TrySpend() => Interlocked.Decrement(ref remaining) >= 0;
}
public sealed class Ambassador(Func<HttpRequestMessage, HttpStatusCode> upstream)
{
    public HttpStatusCode Forward(string uri, AttemptBudget budget)
    {
        var status = HttpStatusCode.ServiceUnavailable;
        while (budget.TrySpend())
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, uri);
            status = upstream(request);
            if ((int)status < 500) break;
        }
        return status;
    }
}
public sealed class ReceiptCache<T>(long lifetime, Func<long> clock)
{
    private readonly Dictionary<string, (long Until, T Value)> items = [];
    public T Read(string key, Func<T> load)
    {
        var now = clock();
        if (items.TryGetValue(key, out var item) && now < item.Until) return item.Value;
        var value = load();
        items[key] = (now + lifetime, value);
        return value;
    }
}
public static class Rollout
{
    public static bool ForPayment(string id, int percent) =>
        SHA256.HashData(Encoding.UTF8.GetBytes(id))[0] * 100 / 256 < percent;
}
public sealed record OutboxHealth(bool ProcessAlive, bool DatabaseWritable, bool BrokerReachable)
{
    public bool Alive => ProcessAlive;
    public bool ReadyToAccept => Alive && DatabaseWritable;
    public bool ReadyToDeliver => ReadyToAccept && BrokerReachable;
}

public sealed class Coordinator
{
    private long expires, epoch;
    private string? owner;
    public int Cursor { get; private set; }
    public long? Acquire(string contender, long tick, long duration)
    {
        if (owner != contender && tick < expires) return null;
        if (owner != contender || tick >= expires) epoch++;
        owner = contender; expires = tick + duration; return epoch;
    }
    public bool Write(long token, long tick, int next)
    {
        if (token != epoch || tick >= expires) return false;
        Cursor = next; return true;
    }
}
public static class PixGateway
{
    public static async Task<HttpRequestMessage> ForwardAsync(HttpRequestMessage incoming, Uri upstream, CancellationToken token = default)
    {
        var route = incoming.RequestUri!.AbsolutePath switch {
            "/pix" => "/payments", "/comprovante" => "/receipts",
            _ => throw new KeyNotFoundException()
        };
        var target = new Uri(upstream, route + incoming.RequestUri.Query);
        var request = new HttpRequestMessage(incoming.Method, target);
        if (incoming.Content != null)
        {
            // This component exercise forwards bounded JSON payment commands.
            request.Content = new ByteArrayContent(await incoming.Content.ReadAsByteArrayAsync(token));
            foreach (var header in incoming.Content.Headers)
                request.Content.Headers.TryAddWithoutValidation(header.Key, header.Value);
        }
        foreach (var name in new[] { "Idempotency-Key", "X-Client-Id", "X-Correlation-Id" })
            if (incoming.Headers.TryGetValues(name, out var values)) request.Headers.Add(name, values);
        return request;
    }
}
public static class PixTrace
{
    public static Activity Consume(string parent)
    {
        var activity = new Activity("consume").SetIdFormat(ActivityIdFormat.W3C);
        activity.SetParentId(parent); return activity.Start();
    }
}
public sealed record ServiceLog(string Payment, int Step, string Service, long Tick);
public static class TraceLogs
{
    public static ServiceLog[] ForPayment(IEnumerable<ServiceLog> logs, string payment) =>
        logs.Where(e => e.Payment == payment).OrderBy(e => e.Step).ToArray();
}
public sealed class WorkerDirectory
{
    private readonly Dictionary<string, long> entries = [];
    public void Heartbeat(string address, long expires) => entries[address] = expires;
    public string[] Active(long now) => entries.Where(p => p.Value > now).Select(p => p.Key).ToArray();
}
public sealed class Adapters<T>
{
    private readonly Dictionary<string, T> registered = new();
    public void Register(string key, T adapter) => registered.Add(key, adapter);
    public T Resolve(string key) => registered[key];
}
public sealed class PartitionedStatements(int partitions)
{
    private readonly Dictionary<int, List<(int Account, long Amount)>> shards = [];
    public void Write(int account, long cents)
    {
        int key = account % partitions;
        if (!shards.TryGetValue(key, out var rows)) shards.Add(key, rows = []);
        rows.Add((account, cents));
    }
    public int PartitionCount => shards.Count;
    public long Total => shards.Values.Sum(rows => rows.Sum(row => row.Amount));
}
public sealed class StranglerReads(Func<string, long> legacy, Func<string, long> next)
{
    public (long Primary, bool Equal) Shadow(string id)
    {
        var primary = legacy(id); return (primary, primary == next(id));
    }
}
