namespace InstantPayments.Lessons.Core.Initiation;

public sealed record PropertyKey<T>(string Name);
public sealed class ReceiptProperties
{
    private readonly Dictionary<string, object> values = [];
    public void Set<T>(PropertyKey<T> key, T value) where T : notnull => values[key.Name] = value;
    public T Get<T>(PropertyKey<T> key) => values[key.Name] is T value
        ? value : throw new FormatException(key.Name);
}
