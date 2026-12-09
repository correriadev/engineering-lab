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
    public void CompositeEntityAbortsHeaderAndChildrenTogether()
    {
        Assert.Throws<IOException>(() => factory.For(db).SaveHold(samplePayment, () => throw new IOException()));
        Assert.Equal(0, db.Scalar("SELECT count(*) FROM payments"));
        new PaymentDao(db).Add(samplePayment);
        // Split commit persists header even if its mandatory child fails to write.
        Assert.Throws<SqliteException>(() => db.Execute("INSERT INTO holds VALUES('missing',8099)"));
        Assert.Equal(1, db.Scalar("SELECT count(*) FROM payments"));
        Assert.Equal(0, db.Scalar("SELECT count(*) FROM holds"));
    }
}
