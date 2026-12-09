namespace InstantPayments.Lessons.Operations.Capacity;

// Half-open probes compete for one slot. Calls rejected while open never touch the partner.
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
