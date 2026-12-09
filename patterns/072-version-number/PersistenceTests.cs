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
    public void VersionNumberIgnoresOldProjectionUpdate()
    {
        var dao = new PaymentDao(db);
        dao.Add(samplePayment);
        void Update(long version, long cents) => db.Execute(
            "UPDATE payments SET cents=$c,version=$v WHERE id='P1' AND version<$v", null, ("$c", cents), ("$v", version));
        Update(2, 8000);
        Update(1, 0);
        Assert.Equal(8000, dao.Get("P1").Cents);
        db.Execute("UPDATE payments SET cents=0,version=1 WHERE id='P1'");
        Assert.Equal(0, dao.Get("P1").Cents);
    }
}
