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
    public void MetadataMappingRetainsHistoricalExternalId()
    {
        db.Execute("CREATE TABLE wires(old_id TEXT, external_id TEXT); INSERT INTO wires VALUES('E1',NULL),(NULL,'E2')");
        // The explicit read mapping spans both schema generations during migration.
        var mapped = db.Read("SELECT coalesce(external_id,old_id) FROM wires ORDER BY 1", r => r.GetString(0));
        Assert.Equal(new[] { "E1", "E2" }, mapped);
        Assert.Equal(1, db.Scalar("SELECT count(external_id) FROM wires"));
    }
}
