namespace InstantPayments.Lessons.Core.Settlement;
public sealed record TransferCommand(string IntentId, long Cents)
{
    public bool Execute(IDictionary<string, long> effects) => effects.TryAdd(IntentId, Cents);
}
