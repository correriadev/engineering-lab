namespace InstantPayments.Lessons.Operations.Closing;

public sealed class SettlementClock
{
    private readonly SortedDictionary<int, List<Action>> actions = [];
    public int Tick { get; private set; }
    public void After(int ticks, Action action)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(ticks);
        int due = Tick + ticks;
        if (!actions.TryGetValue(due, out var bucket)) actions.Add(due, bucket = []);
        bucket.Add(action);
    }
    public void Step()
    {
        Tick++;
        if (actions.Remove(Tick, out var bucket))
            foreach (var action in bucket) action();
    }
}
