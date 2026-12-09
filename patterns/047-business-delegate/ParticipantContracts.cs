namespace InstantPayments.Lessons.Core.Contracts;

public sealed class DestinationDelegate(Func<string, string> resolve)
{
    public string For(string key) => resolve(key);
}
