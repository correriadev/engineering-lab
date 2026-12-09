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
    public void SingleTableInheritanceRejectsHybridMovements()
    {
        db.Execute("""
          CREATE TABLE moves(id TEXT PRIMARY KEY,kind TEXT,original TEXT,
            CHECK((kind='payment' AND original IS NULL) OR (kind='return' AND original IS NOT NULL)));
          INSERT INTO moves VALUES('P1','payment',NULL),('D1','return','P1');
          CREATE TABLE unchecked_moves AS SELECT * FROM moves;
          """);
        Assert.Throws<SqliteException>(() => db.Execute("INSERT INTO moves VALUES('X','payment','P1')"));
        db.Execute("INSERT INTO unchecked_moves VALUES('X','payment','P1')");
        Assert.Equal(1, db.Scalar("SELECT count(*) FROM unchecked_moves WHERE kind='payment' AND original IS NOT NULL"));
    }
}
