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
    public void TableModuleReconcilesOnlyTheSelectedParticipant()
    {
        db.Execute("""
          CREATE TABLE feed(party TEXT,day TEXT,cents INTEGER,matched INTEGER DEFAULT 0);
          INSERT INTO feed(party,day,cents) VALUES('A','2026-01-01',2),('A','2026-01-01',3),('B','2026-01-01',5);
          UPDATE feed SET matched=1 WHERE party='A' AND day='2026-01-01';
          """);
        Assert.Equal(5, db.Scalar("SELECT sum(cents) FROM feed WHERE matched=1"));
        db.Execute("UPDATE feed SET matched=1 WHERE day='2026-01-01'");
        Assert.Equal(10, db.Scalar("SELECT sum(cents) FROM feed WHERE matched=1"));
    }
}
