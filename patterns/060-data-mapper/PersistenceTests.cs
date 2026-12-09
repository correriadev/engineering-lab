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
    public void DataMapperKeepsScaleIdentityAndVersion()
    {
        var dao = new PaymentDao(db);
        dao.Add(samplePayment);
        Assert.Equal(samplePayment, dao.Get(samplePayment.Id));
        Assert.Equal(80, db.Scalar("SELECT CAST(cents/100 AS INTEGER) FROM payments"));
    }
}
