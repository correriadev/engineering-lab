namespace InstantPayments.Lessons.Operations.Concurrency;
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
