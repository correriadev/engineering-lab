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
    public void SerializedEntityReadsPreviousSchemaAfterRename()
    {
        const string old = """{"id":"P1","party":"B","centavos":8099}""";
        Assert.Equal(pix with { Version = 0 }, SnapshotCodec.Read(old));
        Assert.Equal(pix, SnapshotCodec.Read(SnapshotCodec.Write(pix)));
        Assert.Null(Type.GetType("Legacy.Ledger.Reservation, Renamed.Assembly"));
    }
}
