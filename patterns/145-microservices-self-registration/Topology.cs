namespace InstantPayments.Lessons.Operations.Topology;
public sealed class WorkerDirectory
{
    private readonly Dictionary<string, long> entries = [];
    public void Heartbeat(string address, long expires) => entries[address] = expires;
    public string[] Active(long now) => entries.Where(p => p.Value > now).Select(p => p.Key).ToArray();
}
