namespace InstantPayments.Lessons.Operations.Composition;

public sealed class Balance(long available)
{
    public long Available { get; private set; } = available;
    public void Reserve(long cents)
    {
        if (cents <= 0 || cents > Available) throw new InvalidOperationException("balance");
        Available -= cents;
    }
}

public interface IBalances { Balance For(string account); }
public sealed class Accounts : IBalances
{
    private readonly Dictionary<string,Balance> rows = [];
    public Balance For(string account) => rows[account];
    public void Seed(string account, long amount) => rows.Add(account, new Balance(amount));
}
public sealed class ReserveFunds(IBalances accounts, Func<long> clock)
{
    public (long Left, long Tick) For(string account, long cents)
    {
        var balance = accounts.For(account); balance.Reserve(cents); return (balance.Available, clock());
    }
}

public sealed class Locator
{
    private readonly Dictionary<Type,object> entries = [];
    public void Register<T>(T value) where T : notnull => entries[typeof(T)] = value;
    public T Resolve<T>() where T : notnull => (T)entries[typeof(T)];
}
