namespace InstantPayments.Lessons.Core.Settlement;

public enum Phase { Accepted, Pending, Settled, Rejected }
public sealed class PaymentState
{
    public Phase Current { get; private set; } = Phase.Accepted;
    public void Accept(Phase next)
    {
        if (Current is Phase.Settled or Phase.Rejected) return;
        if (next != Phase.Accepted) Current = next;
    }
}
