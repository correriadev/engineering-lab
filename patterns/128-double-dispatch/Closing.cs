namespace InstantPayments.Lessons.Operations.Closing;

public interface IMovementVisitor
{
    long Visit(Credit credit);
    long Visit(Refund refund);
}

public interface IAudit<in T> { void Inspect(T movement); }
public abstract record Movement(int Id, string Account, long Amount)
{
    public abstract long Accept(IMovementVisitor visitor);
    public abstract bool TryAudit(object audit);
}

public sealed record Credit(int Number, string Owner, long Cents) : Movement(Number, Owner, Cents)
{
    public override long Accept(IMovementVisitor visitor) => visitor.Visit(this);
    public override bool TryAudit(object audit)
    {
        if (audit is not IAudit<Credit> typed) return false;
        typed.Inspect(this);
        return true;
    }
}

public sealed record Refund(int Number, string Owner, long Cents) : Movement(Number, Owner, Cents)
{
    public override long Accept(IMovementVisitor visitor) => visitor.Visit(this);
    public override bool TryAudit(object audit)
    {
        if (audit is not IAudit<Refund> typed) return false;
        typed.Inspect(this);
        return true;
    }
}

public sealed class Net : IMovementVisitor
{
    public long Visit(Credit credit) => credit.Amount;
    public long Visit(Refund refund) => -refund.Amount;
}

public sealed class GrossVolume : IMovementVisitor
{
    public long Visit(Credit credit) => credit.Amount;
    public long Visit(Refund refund) => refund.Amount;
}
