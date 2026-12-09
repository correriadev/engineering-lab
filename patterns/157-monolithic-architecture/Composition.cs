using System.Globalization;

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

public sealed class StatementLayer(IBalances accounts)
{
    public long Available(string account) => accounts.For(account).Available;
}
public sealed class ReceiptPage(StatementLayer service)
{
    public string Display(string account) => service.Available(account).ToString(CultureInfo.InvariantCulture);
}

public sealed class PaymentService(IBalances balances)
{
    private readonly Dictionary<string,(string Account, long Amount)> intents = [];
    public void Initiate(string id, string account, long amount)
    {
        if (intents.TryGetValue(id, out var original))
        {
            if (original != (account, amount)) throw new InvalidOperationException("conflict");
            return;
        }
        balances.For(account).Reserve(amount);
        intents.Add(id, (account, amount));
    }
}
