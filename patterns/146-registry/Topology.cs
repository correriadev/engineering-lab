namespace InstantPayments.Lessons.Operations.Topology;
public sealed class Adapters<T>
{
    private readonly Dictionary<string, T> registered = new();
    public void Register(string key, T adapter) => registered.Add(key, adapter);
    public T Resolve(string key) => registered[key];
}
