namespace InstantPayments.Lessons.Operations.Topology;
public sealed class ReceiptCache<T>(long lifetime, Func<long> clock)
{
    private readonly Dictionary<string, (long Until, T Value)> items = [];
    public T Read(string key, Func<T> load)
    {
        var now = clock();
        if (items.TryGetValue(key, out var item) && now < item.Until) return item.Value;
        var value = load();
        items[key] = (now + lifetime, value);
        return value;
    }
}
