namespace InstantPayments.Lessons.Operations.Concurrency;
public sealed class LockedAccount(long balance)
{
    private readonly object gate = new();
    public bool Reserve(long amount)
    {
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
        lock (gate)
        {
            if (balance < amount) return false;
            balance -= amount; return true;
        }
    }
}
