namespace InstantPayments.Lessons.Core.Contracts;

public sealed class ReceiptProxy(Func<string, string> read)
{
    private readonly Dictionary<(string Owner, string Id), string> cache = [];
    public string Get(string owner, string id, string caller)
    {
        if (owner != caller) throw new UnauthorizedAccessException();
        if (!cache.TryGetValue((owner, id), out var result)) cache[(owner, id)] = result = read(id);
        return result;
    }
}
