namespace InstantPayments.Lessons.Operations.Composition;

public readonly record struct InstantPaymentKey
{
    public string Value { get; }
    public InstantPaymentKey(string text) => Value = text.Trim().ToLowerInvariant();
}
