namespace InstantPayments.Lessons.Operations.Topology;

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
