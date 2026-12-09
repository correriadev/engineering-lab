namespace InstantPayments.Lessons.Operations.Composition;
public sealed class PartnerClients(long lifetime)
{
    public sealed record Client(string Partner);
    private readonly Dictionary<string, (Client Client, long Until)> clients = [];
    public Client Get(string partner, long now)
    {
        foreach (var key in clients.Where(p => p.Value.Until <= now).Select(p => p.Key).ToArray()) clients.Remove(key);
        if (!clients.TryGetValue(partner, out var entry))
            clients.Add(partner, entry = (new(partner), now + lifetime));
        return entry.Client;
    }
    public int Count => clients.Count;
}
