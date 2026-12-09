namespace InstantPayments.Lessons.Operations.Topology;
public sealed class StranglerReads(Func<string, long> legacy, Func<string, long> next)
{
    public (long Primary, bool Equal) Shadow(string id)
    {
        var primary = legacy(id); return (primary, primary == next(id));
    }
}
