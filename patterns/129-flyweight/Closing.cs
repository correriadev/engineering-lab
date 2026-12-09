namespace InstantPayments.Lessons.Operations.Closing;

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
