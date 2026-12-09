using Microsoft.Data.Sqlite;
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
    public void TableInheritanceRequiresTheBaseRecord()
    {
        db.Execute("""
          CREATE TABLE moves(id TEXT PRIMARY KEY,cents INTEGER);
          CREATE TABLE returns(id TEXT PRIMARY KEY REFERENCES moves(id), original TEXT);
          CREATE TABLE loose_returns(id TEXT PRIMARY KEY, original TEXT);
          INSERT INTO moves VALUES('D1',2000);
          INSERT INTO returns VALUES('D1','P1');
          """);
        Assert.Equal(2000, db.Scalar("SELECT cents FROM moves JOIN returns USING(id)"));
        Assert.Throws<SqliteException>(() => db.Execute("INSERT INTO returns VALUES('missing','P1')"));
        db.Execute("INSERT INTO loose_returns VALUES('missing','P1')");
        Assert.Equal(1, db.Scalar("SELECT count(*) FROM loose_returns LEFT JOIN moves USING(id) WHERE moves.id IS NULL"));
    }
}
