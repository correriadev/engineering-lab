namespace InstantPayments.Lessons.Operations.Portal;

public sealed record PaymentView(string Id, string Status, long Cents, int Version);
public sealed record Section(string Name, string? Value);
public static class Sections
{
    public static Section Load(string name, Func<string> reader)
    {
        try { return new(name, reader()); } catch (IOException) { return new(name,null); }
    }
    public static Section[] Compose(params (string Name, Func<string> Read)[] modules) =>
        modules.Select(m => Load(m.Name, m.Read)).ToArray();
}
