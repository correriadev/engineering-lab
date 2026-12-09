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
    public void LazyLoadingAvoidsOneDatabaseReadPerListItem()
    {
        var dao = new PaymentDao(db);
        for (int i = 0; i < 100; i++) dao.Add(pix with { Id = $"P{i:D3}" });
        var ids = db.Read("SELECT id FROM payments", r => r.GetString(0));
        var before = db.Reads;
        var deferred = ids.Select(id => new Lazy<Entry>(() => dao.Get(id))).ToArray();
        Assert.Equal(before, db.Reads);
        _ = deferred[23].Value;
        Assert.Equal(before + 1, db.Reads);
        var eager = ids.Select(dao.Get).ToArray();
        Assert.Equal(100, eager.Length);
        Assert.Equal(before + 101, db.Reads);
    }
}
