using System.Text.Json;
using Microsoft.Data.Sqlite;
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
    public void CompositeEntityAbortsHeaderAndChildrenTogether()
    {
        Assert.Throws<IOException>(() => factory.For(db).SaveHold(pix, () => throw new IOException()));
        Assert.Equal(0, db.Scalar("SELECT count(*) FROM payments"));
        new PaymentDao(db).Add(pix);
        // Split commit persists header even if its mandatory child fails to write.
        Assert.Throws<SqliteException>(() => db.Execute("INSERT INTO holds VALUES('missing',8099)"));
        Assert.Equal(1, db.Scalar("SELECT count(*) FROM payments"));
        Assert.Equal(0, db.Scalar("SELECT count(*) FROM holds"));
    }

    [Fact]
    public void DaoFactoryKeepsWritersInTheSameProfile()
    {
        var separate = new DaoFactory(Path.Combine(directory, "unrelated.db"));
        using var other = separate.Open();
        factory.For(db).SaveHold(pix);
        Assert.Equal(1, db.Scalar("SELECT count(*) FROM outbox"));
        new PaymentDao(other).Add(pix with { Id = "P2" });
        Assert.Throws<SqliteException>(() => db.Execute("INSERT INTO holds VALUES('P2',8099)"));
        Assert.Equal(1, other.Scalar("SELECT count(*) FROM payments"));
    }

    [Fact]
    public void DaoLimitsReadScopeWithoutAuthorizingMoney()
    {
        var dao = new PaymentDao(db);
        dao.Add(pix);
        dao.Add(pix with { Id = "P2", Party = "C" });
        Assert.Equal(pix, Assert.Single(dao.ByParty("B", 1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => dao.ByParty("B", -1));
        // A DAO deciding business based on record existence misclassifies an unconfirmed payment.
        Assert.True(dao.ByParty("B", 10).Any());
        Assert.Equal(0, db.Scalar("SELECT count(*) FROM debits"));
    }

    [Fact]
    public void DataMapperKeepsScaleIdentityAndVersion()
    {
        var dao = new PaymentDao(db);
        dao.Add(pix);
        Assert.Equal(pix, dao.Get(pix.Id));
        Assert.Equal(80, db.Scalar("SELECT CAST(cents/100 AS INTEGER) FROM payments"));
    }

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

    [Fact]
    public void MetadataMappingRetainsHistoricalExternalId()
    {
        db.Execute("CREATE TABLE wires(old_id TEXT, external_id TEXT); INSERT INTO wires VALUES('E1',NULL),(NULL,'E2')");
        // The explicit read mapping spans both schema generations during migration.
        var mapped = db.Read("SELECT coalesce(external_id,old_id) FROM wires ORDER BY 1", r => r.GetString(0));
        Assert.Equal(new[] { "E1", "E2" }, mapped);
        Assert.Equal(1, db.Scalar("SELECT count(external_id) FROM wires"));
    }

    [Fact]
    public void OptimisticOfflineLockRejectsStaleWriter()
    {
        using var other = factory.Open();
        var first = new WalletRepository(db);
        var second = new WalletRepository(other);
        var a = first.Load("A");
        var b = second.Load("A");
        Assert.True(first.Reserve(a, 8000));
        Assert.False(second.Reserve(b, 8000));
        Assert.Equal(new WalletSnapshot("A", 2000, 1), first.Load("A"));
        other.Execute("UPDATE wallets SET available=$stale WHERE id='A'", null, ("$stale", b.Available - 5000));
        Assert.Equal(5000, first.Load("A").Available);
    }

    [Fact]
    public void RepositoryEnforcesPositiveReservation()
    {
        var repository = new WalletRepository(db);
        Assert.Throws<ArgumentOutOfRangeException>(() => repository.Reserve(repository.Load("A"), -8000));
        db.Execute("UPDATE wallets SET available=available-(-8000) WHERE id='A'");
        Assert.Equal(18000, repository.Load("A").Available);
    }

    [Fact]
    public void SerializedEntityReadsPreviousSchemaAfterRename()
    {
        const string old = """{"id":"P1","party":"B","centavos":8099}""";
        Assert.Equal(pix with { Version = 0 }, SnapshotCodec.Read(old));
        Assert.Equal(pix, SnapshotCodec.Read(SnapshotCodec.Write(pix)));
        Assert.Null(Type.GetType("Legacy.Ledger.Reservation, Renamed.Assembly"));
    }

    [Fact]
    public void SerializedLobNeedsSeparateSearchableFields()
    {
        db.Execute("CREATE TABLE docs(id TEXT PRIMARY KEY, status TEXT, envelope TEXT); CREATE INDEX docs_status ON docs(status)");
        int parsed = 0;
        for (int i = 0; i < 75; i++)
        {
            string status = i == 36 ? "divergent" : "matched";
            db.Execute("INSERT INTO docs VALUES($id,$status,$json)", null, ("$id", $"P{i}"), ("$status", status),
                ("$json", JsonSerializer.Serialize(new { status })));
        }
        var indexed = db.Read("SELECT id FROM docs WHERE status='divergent'", r => r.GetString(0)).Single();
        string? scanned = null;
        foreach (var row in db.Read("SELECT id,envelope FROM docs", r => (r.GetString(0), r.GetString(1))))
        {
            using var doc = JsonDocument.Parse(row.Item2);
            parsed++;
            if (doc.RootElement.GetProperty("status").GetString() == "divergent") scanned = row.Item1;
        }
        Assert.Equal("P36", indexed);
        Assert.Equal(indexed, scanned);
        Assert.Equal(75, parsed);
    }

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

    [Fact]
    public void VersionNumberIgnoresOldProjectionUpdate()
    {
        var dao = new PaymentDao(db);
        dao.Add(pix);
        void Update(long version, long cents) => db.Execute(
            "UPDATE payments SET cents=$c,version=$v WHERE id='P1' AND version<$v", null, ("$c", cents), ("$v", version));
        Update(2, 8000);
        Update(1, 0);
        Assert.Equal(8000, dao.Get("P1").Cents);
        db.Execute("UPDATE payments SET cents=0,version=1 WHERE id='P1'");
        Assert.Equal(0, dao.Get("P1").Cents);
    }

    [Fact]
    public void WriteAheadLogRecoversAfterFlushBeforeProjection()
    {
        var journal = new FileJournal(directory);
        Assert.Throws<IOException>(() => journal.Append("P1", 8000, () => throw new IOException()));
        Assert.Equal(8000, new FileJournal(directory).Recover());
        // ACK-in-memory before flush leaves no replayable P2 when the process is discarded.
        var volatileWrites = new Dictionary<string, long> { { "P2", 2000 } };
        volatileWrites.Clear();
        Assert.Equal(8000, new FileJournal(directory).Recover());
        Assert.Empty(volatileWrites);
    }
}
