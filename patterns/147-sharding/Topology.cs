namespace InstantPayments.Lessons.Operations.Topology;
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
