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
public sealed class PaymentFixture
{
    public Balance Account { get; init; } = new(10000);
    public string Status { get; init; } = "accepted";
    public static PaymentFixture Pending() => new() { Status = "reconciling" };
}
