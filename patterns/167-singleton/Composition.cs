namespace InstantPayments.Lessons.Operations.Composition;
public sealed class StatusCatalog
{
    public static StatusCatalog Instance { get; } = new();
    private StatusCatalog() { }
    public string Decode(int status) => status switch { 0 => "settled", 1 => "rejected", _ => "unknown" };
}
