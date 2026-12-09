namespace InstantPayments.Lessons.Operations.Capacity;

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
            catch (IOException) { return (source.Key, (long?)null); }
        });
        var results = await Task.WhenAll(probes);
        return (results.Sum(r => r.Item2 ?? 0), results.Where(r => r.Item2 is null).Select(r => r.Key).ToArray());
    }
    public static async Task<T> Retry<T>(string id, int maxAttempts, Func<string, CancellationToken, Task<T>> operation,
        CancellationToken deadline = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxAttempts);
        for (int attempt = 1; ; attempt++)
        {
            deadline.ThrowIfCancellationRequested();
            try { return await operation(id, deadline); }
            catch (IOException) when (attempt < maxAttempts) { }
        }
    }
}
