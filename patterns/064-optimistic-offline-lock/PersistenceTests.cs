using InstantPayments.Lessons.Core.Persistence;

namespace InstantPayments.Lessons.Core.Tests;

public sealed class PersistenceTests : IDisposable
{
    private readonly string directory = Directory.CreateTempSubdirectory("instant-payment-ledger-").FullName;
    private readonly DaoFactory factory;
    private readonly LedgerConnection db;
    public PersistenceTests()
    {
        factory = new(Path.Combine(directory, "ledger.db"));
        db = factory.Open();
    }
    public void Dispose() { db.Dispose(); Directory.Delete(directory, true); }

    [Fact]
    public void OptimisticOfflineLockRejectsStaleWriter()
    {
        using var other = factory.Open();
        var first = new WalletRepository(db);
        var second = new WalletRepository(other);
        var a = first.Load("A");
        var b = second.Load("A");
        Assert.True(first.Reserve(a, 8000));
        Assert.False(second.Reserve(b, 8000));
        Assert.Equal(new WalletSnapshot("A", 2000, 1), first.Load("A"));
        other.Execute("UPDATE wallets SET available=$stale WHERE id='A'", null, ("$stale", b.Available - 5000));
        Assert.Equal(5000, first.Load("A").Available);
    }
}
