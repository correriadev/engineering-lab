namespace InstantPayments.Lessons.Core.Policies;

public sealed class Wallet(long initial)
{
    public long Available { get; private set; } = initial;
    public long Held { get; private set; }
    public long Debited { get; private set; }
    public void Reserve(long cents)
    {
        if (cents <= 0 || cents > Available) throw new InvalidOperationException("Insufficient funds");
        Available -= cents;
        Held += cents;
    }
    public void Confirm(long cents) { ConsumeHold(cents); Debited += cents; }
    public void Release(long cents) { ConsumeHold(cents); Available += cents; }
    private void ConsumeHold(long cents)
    {
        if (cents <= 0 || cents > Held) throw new InvalidOperationException("Insufficient hold");
        Held -= cents;
    }
}

public interface INotice { void Send(string id); }
public sealed class NoNotice : INotice { public void Send(string id) { } }

public abstract record SettlementAnswer
{
    public abstract void Apply(Wallet wallet, long cents);
    public sealed record Confirmed : SettlementAnswer
    {
        public override void Apply(Wallet wallet, long cents) => wallet.Confirm(cents);
    }
    public sealed record Rejected : SettlementAnswer
    {
        public override void Apply(Wallet wallet, long cents) => wallet.Release(cents);
    }
    public sealed record Unknown : SettlementAnswer
    {
        public override void Apply(Wallet wallet, long cents) { } // Keep the reservation for reconciliation.
    }
}
