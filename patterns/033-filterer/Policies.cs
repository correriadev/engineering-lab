namespace InstantPayments.Lessons.Core.Policies;
public sealed record Divergence(string Participant, DateOnly Date, string Id);

public sealed record Divergences(IReadOnlyList<Divergence> Rows)
{
    public Divergences Filter(Func<Divergence, bool> predicate) => new(Rows.Where(predicate).ToArray());
}
