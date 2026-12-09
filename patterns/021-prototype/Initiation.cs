namespace InstantPayments.Lessons.Core.Initiation;

public sealed record Draft(string Destination, List<string> Notes)
{
    public Draft CopyTo(string destination) => new(destination, [.. Notes]);
}
