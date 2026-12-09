namespace InstantPayments.Lessons.Operations.Concurrency;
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
