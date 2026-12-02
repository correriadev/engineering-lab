namespace Pix.Lessons.Operations.Closing;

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

public sealed class Statement
{
    private readonly List<Movement> rows = [];
    private long? net;
    public void Apply(Movement row) { rows.Add(row); net = null; }
    public long Total => net ??= ClosingLedger.ByAccount(rows).Values.Sum();
}

public sealed record Snapshot(int Count, long Net);
public sealed class Dashboard
{
    private Snapshot current = new(0, 0);
    public Snapshot Read() => Volatile.Read(ref current);
    public void Refresh(Movement[] rows, Action beforePublish)
    {
        var next = new Snapshot(rows.Length, ClosingLedger.ByAccount(rows).Values.Sum());
        beforePublish();
        Interlocked.Exchange(ref current, next);
    }
}

public sealed record Institution(string Code);
public sealed record Entry(Institution Institution, long Cents);
public sealed class Institutions
{
    private readonly Dictionary<string, Institution> known = [];
    public Entry Entry(string institution, long cents)
    {
        if (!known.TryGetValue(institution, out var item))
            known.Add(institution, item = new(institution));
        return new(item, cents);
    }
}

public static class StatementPages
{
    // IDs are increasing and immutable; the watermark defines the visible window.
    public static IEnumerable<int[]> Read(List<int> ids, int size)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size);
        int watermark = ids.DefaultIfEmpty().Max();
        int last = 0;
        while (true)
        {
            var page = ids.Where(id => id > last && id <= watermark).Order().Take(size).ToArray();
            if (page.Length == 0) yield break;
            last = page[^1];
            yield return page;
        }
    }
}

public sealed record Point(string Name, int X, int Y);
public sealed class SupportMap(IEnumerable<Point> points, int cellSize)
{
    private int Cell(int x) => (int)Math.Floor((double)x / cellSize);
    private readonly Point[] all = points.ToArray();
    public IEnumerable<Point> Within(int x, int y, int radius)
    {
        var cells = all.ToLookup(p => (Cell(p.X), Cell(p.Y)));
        for (var a = Cell(x - radius); a <= Cell(x + radius); a++)
            for (var b = Cell(y - radius); b <= Cell(y + radius); b++)
                foreach (var p in cells[(a, b)])
                    if (Math.Pow(x - p.X, 2) + Math.Pow(y - p.Y, 2) <= Math.Pow(radius, 2))
                        yield return p;
    }
}

public sealed class SettlementClock
{
    private readonly SortedDictionary<int, List<Action>> actions = [];
    public int Tick { get; private set; }
    public void After(int ticks, Action action)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(ticks);
        int due = Tick + ticks;
        if (!actions.TryGetValue(due, out var bucket)) actions.Add(due, bucket = []);
        bucket.Add(action);
    }
    public void Step()
    {
        Tick++;
        if (actions.Remove(Tick, out var bucket))
            foreach (var action in bucket) action();
    }
}

public sealed record SimPayment(int Id, int Due, bool Settled)
{
    public SimPayment Update(int tick) => this with { Settled = Settled || tick >= Due };
}

public static class Locality
{
    public sealed record Node(long Amount, Node? Next);
    public static long Sum(long[] amounts) => amounts.Sum();
    public static long Sum(Node? cursor)
    {
        long sum = 0;
        while (cursor != null) { sum += cursor.Amount; cursor = cursor.Next; }
        return sum;
    }
}
