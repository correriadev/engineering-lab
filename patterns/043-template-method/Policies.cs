using System.Globalization;

namespace InstantPayments.Lessons.Core.Policies;

public sealed record Request(string Id, string Destination, long Cents, bool Active = true);
public sealed record Issue(string PaymentId, string Field);

public static class Policies
{
    public static Func<Request, bool> AtMost(long limit) => payment => payment.Cents <= limit;
    public static Func<Request, bool> And(Func<Request, bool> left, Func<Request, bool> right)
        => payment => left(payment) && right(payment);
    public static Func<Request, bool> Eligible(long limit) => And(
        r => r.Active && !string.IsNullOrWhiteSpace(r.Destination),
        And(r => r.Cents > 0, AtMost(limit)));

    public static IReadOnlyList<Issue> Validate(IEnumerable<Request> rows)
    {
        List<Issue> found = [];
        foreach (var row in rows) Collect(row, found);
        return found;
    }
    public static void Collect(Request row, ICollection<Issue> issues)
    {
        if (row.Cents <= 0) issues.Add(new(row.Id, "amount"));
        if (string.IsNullOrWhiteSpace(row.Destination)) issues.Add(new(row.Id, "destination"));
        if (!row.Active) issues.Add(new(row.Id, "inactive"));
    }

    public static Func<T, V> Then<T, U, V>(this Func<T, U> first, Func<U, V> next)
        => input => next(first(input));

    public static Action RetryOnce(Action next) => () =>
    {
        try { next(); }
        catch (TimeoutException) { next(); }
    };
    public static Action Measure(Action next, Action onAttempt) => () => { onAttempt(); next(); };
}

public abstract class Importer
{
    protected abstract Request Parse(string line);
    public IReadOnlyList<Request> Import(IEnumerable<string> input)
    {
        var rows = input.Select(Parse).ToArray();
        if (Policies.Validate(rows).Count > 0) throw new FormatException("Invalid settlement batch");
        return rows;
    }
    protected static Request Split(string line, char sep)
    {
        var parts = line.Split(sep);
        return new(parts[0], parts[1], long.Parse(parts[2], CultureInfo.InvariantCulture));
    }
}
public sealed class CsvImporter : Importer { protected override Request Parse(string line) => Split(line, ','); }
public sealed class PipeImporter : Importer { protected override Request Parse(string line) => Split(line, '|'); }
