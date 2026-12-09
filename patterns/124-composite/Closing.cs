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

public static class ClosingLedger
{
    public static Dictionary<string, long> ByAccount(IEnumerable<Movement> rows) =>
        rows.DistinctBy(m => m.Id).GroupBy(m => m.Account)
            .ToDictionary(g => g.Key, g => g.Sum(m => m.Accept(new Net())));

    // Partition by identity before reducing. Duplicates may appear in different source chunks.
    public static long ParallelNet(IEnumerable<Movement> rows, int partitions) =>
        rows.GroupBy(m => m.Id % partitions).AsParallel()
            .Select(partition => ByAccount(partition).Values.Sum()).Sum();

    public static void Import(IEnumerable<string> rows, Action<long> publish)
    {
        var parsed = rows.Select(row => long.Parse(row, System.Globalization.CultureInfo.InvariantCulture));
        publish(parsed.Sum());
    }
}

public interface IBatch { IEnumerable<Movement> Items(); }
public sealed record Item(Movement Movement) : IBatch
{
    public IEnumerable<Movement> Items() { yield return Movement; }
}
public sealed record Batch(params IBatch[] Children) : IBatch
{
    public IEnumerable<Movement> Items() => Children.SelectMany(child => child.Items());
    public long Close() => ClosingLedger.ByAccount(Items()).Values.Sum();
}
