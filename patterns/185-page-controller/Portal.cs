namespace InstantPayments.Lessons.Operations.Portal;

public sealed class DivergencePage(Func<string, string> resolve)
{
    public string Open(string id) => string.IsNullOrWhiteSpace(id)
        ? throw new ArgumentException("id") : resolve(id);
}
