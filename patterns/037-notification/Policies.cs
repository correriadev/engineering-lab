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
