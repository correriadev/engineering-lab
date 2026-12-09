using Microsoft.Data.Sqlite;
using InstantPayments.Lessons.Core.Persistence;

namespace InstantPayments.Lessons.Core.Tests;

public sealed class PersistenceTests : IDisposable
{
    private readonly string directory = Directory.CreateTempSubdirectory("instant-payment-ledger-").FullName;
    private readonly DaoFactory factory;
    private readonly LedgerConnection db;
    private readonly Entry samplePayment = new("P1", "B", 8099, 1);
    public PersistenceTests()
    {
        factory = new(Path.Combine(directory, "ledger.db"));
        db = factory.Open();
    }
    public void Dispose() { db.Dispose(); Directory.Delete(directory, true); }

    [Fact]
    public void DaoFactoryKeepsWritersInTheSameProfile()
    {
        var separate = new DaoFactory(Path.Combine(directory, "unrelated.db"));
        using var other = separate.Open();
        factory.For(db).SaveHold(samplePayment);
        Assert.Equal(1, db.Scalar("SELECT count(*) FROM outbox"));
        new PaymentDao(other).Add(samplePayment with { Id = "P2" });
        Assert.Throws<SqliteException>(() => db.Execute("INSERT INTO holds VALUES('P2',8099)"));
        Assert.Equal(1, other.Scalar("SELECT count(*) FROM payments"));
    }
}
