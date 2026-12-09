namespace InstantPayments.Lessons.Core.Initiation;

public interface IReceiptLookup { string Get(string id); }
public sealed class Extensions
{
    private readonly Dictionary<Type, object> byType = [];
    public void Register<T>(T value) where T : class => byType[typeof(T)] = value;
    public T? Find<T>() where T : class => byType.GetValueOrDefault(typeof(T)) as T;
}
