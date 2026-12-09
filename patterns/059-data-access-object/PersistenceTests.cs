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
    public void DaoLimitsReadScopeWithoutAuthorizingMoney()
    {
        var dao = new PaymentDao(db);
        dao.Add(samplePayment);
        dao.Add(samplePayment with { Id = "P2", Party = "C" });
        Assert.Equal(samplePayment, Assert.Single(dao.ByParty("B", 1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => dao.ByParty("B", -1));
        // A DAO deciding business based on record existence misclassifies an unconfirmed payment.
        Assert.True(dao.ByParty("B", 10).Any());
        Assert.Equal(0, db.Scalar("SELECT count(*) FROM debits"));
    }
}
