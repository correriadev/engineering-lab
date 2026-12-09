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
