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
    public void RepositoryEnforcesPositiveReservation()
    {
        var repository = new WalletRepository(db);
        Assert.Throws<ArgumentOutOfRangeException>(() => repository.Reserve(repository.Load("A"), -8000));
        db.Execute("UPDATE wallets SET available=available-(-8000) WHERE id='A'");
        Assert.Equal(18000, repository.Load("A").Available);
    }
}
