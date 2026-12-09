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
    public void SerializedEntityReadsPreviousSchemaAfterRename()
    {
        const string old = """{"id":"P1","party":"B","centavos":8099}""";
        Assert.Equal(samplePayment with { Version = 0 }, SnapshotCodec.Read(old));
        Assert.Equal(samplePayment, SnapshotCodec.Read(SnapshotCodec.Write(samplePayment)));
        Assert.Null(Type.GetType("Legacy.Ledger.Reservation, Renamed.Assembly"));
    }
}
