namespace InstantPayments.Lessons.Core.Settlement;

public enum Phase { Accepted, Pending, Settled, Rejected }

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
