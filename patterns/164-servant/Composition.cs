namespace InstantPayments.Lessons.Operations.Composition;

public sealed class Balance(long available)
{
    public long Available { get; private set; } = available;
    public void Reserve(long cents)
    {
        if (cents <= 0 || cents > Available) throw new InvalidOperationException("balance");
        Available -= cents;
    }
}

public interface IReceiptIdentity { string Identifier { get; } }
public sealed record OutgoingReceipt(string Identifier) : IReceiptIdentity;
public sealed record RefundReceipt(string Identifier) : IReceiptIdentity;
public static class ReceiptPrivacy
{
    public static string Mask(IReceiptIdentity receipt)
    {
        var id = receipt.Identifier;
        return new string('*', Math.Max(0, id.Length - 3)) + id[^Math.Min(3, id.Length)..];
    }
}
