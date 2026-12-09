namespace InstantPayments.Lessons.Core.Contracts;

public sealed class VirtualReceipt(string id, Func<string, string> load)
{
    private readonly Lazy<string> document = new(() => load(id));
    public string Id { get; } = id;
    public string Open() => document.Value;
}
