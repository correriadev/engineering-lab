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
