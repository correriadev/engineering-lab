using System.Text.Json;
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
}
