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
    public void UnitOfWorkIncludesDurableOutbox()
    {
        Assert.Throws<IOException>(() => factory.For(db).SaveHold(pix, () => throw new IOException()));
        using var independent = factory.Open();
        Assert.Equal(0, independent.Scalar("SELECT count(*) FROM holds"));
        factory.For(db).SaveHold(pix);
        Assert.Equal(1, independent.Scalar("SELECT count(*) FROM holds JOIN outbox USING(id)"));
        new PaymentDao(db).Add(pix with { Id = "P2" });
        db.Execute("INSERT INTO holds VALUES('P2',8099)");
        Assert.Equal(1, independent.Scalar("SELECT count(*) FROM holds LEFT JOIN outbox USING(id) WHERE outbox.id IS NULL"));
    }
}
