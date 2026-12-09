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

public abstract class PartnerBehavior
{
    private readonly List<string> responses = [];
    public IReadOnlyList<string> Responses => responses.AsReadOnly();
    protected void Confirm() => responses.Add("settled");
    protected void Reject() => responses.Add("rejected");
    public abstract void Process(long cents);
}
public sealed class ThresholdBehavior(long maximum) : PartnerBehavior
{
    public override void Process(long cents) { if (cents <= maximum) Confirm(); else Reject(); }
}
