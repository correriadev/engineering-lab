namespace InstantPayments.Lessons.Core.Policies;

public sealed class ReserveScript
{
    private readonly object gate = new();
    private readonly Dictionary<string, long> balance;
    private sealed record Payment(string Account, long Original, bool Settled = false, long Returned = 0);
    private readonly Dictionary<string, Payment> payments = [];
    private readonly HashSet<string> returns = [];
    public ReserveScript(string account, long cents) => balance = new() { [account] = cents };
    public bool Run(string account, string id, long cents)
    {
        lock (gate)
        {
            if (payments.ContainsKey(id) || cents <= 0 || balance[account] < cents) return false;
            payments.Add(id, new Payment(account, cents));
            balance[account] -= cents;
            return true;
        }
    }
    public void Settle(string id)
    {
        lock (gate) payments[id] = payments[id] with { Settled = true };
    }

    public bool Return(string id, string returnId, long cents)
    {
        lock (gate)
        {
            var payment = payments[id];
            if (!payment.Settled || cents <= 0 || cents > payment.Original - payment.Returned) return false;
            if (!returns.Add(returnId)) return false;
            payments[id] = payment with { Returned = payment.Returned + cents };
            balance[payment.Account] += cents;
            return true;
        }
    }
    public long Available(string account) { lock (gate) return balance[account]; }
}
