using Pix.Lessons.Core.Persistence;

namespace Pix.Lessons.Core.Tests;

public sealed class PersistenceTests : IDisposable
{
    private readonly string directory = Directory.CreateTempSubdirectory("pix-ledger-").FullName;
    private readonly DaoFactory factory;
    private readonly LedgerConnection db;
    private readonly Entry pix = new("P1", "B", 8099, 1);
    public PersistenceTests()
    {
        factory = new(Path.Combine(directory, "ledger.db"));
        db = factory.Open();
    }
    public void Dispose() { db.Dispose(); Directory.Delete(directory, true); }

    [Fact]
    public void IdentityMapIsScopedToOneSession()
    {
        var dao = new PaymentDao(db);
        dao.Add(pix);
        var first = new IdentityMap(dao);
        Assert.Same(first.Get("P1"), first.Get("P1"));
        db.Execute("UPDATE payments SET version=2 WHERE id='P1'");
        Assert.Equal(2, new IdentityMap(dao).Get("P1").Version);
        Assert.Equal(1, first.Get("P1").Version);
    }
}
