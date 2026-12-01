using Microsoft.Data.Sqlite;

namespace Pix.Participant;

public sealed class ParticipantStore
{
    private readonly string _connectionString;
    private const string Columns = "EndToEndId, Pagador, Recebedor, ValorCentavos, Status, OriginalEndToEndId";

    public ParticipantStore(string path)
    {
        var fullPath = Path.GetFullPath(path);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
        _connectionString = new SqliteConnectionStringBuilder { DataSource = fullPath }.ToString();
    }

    public void Initialize()
    {
        using var db = Open();
        using var cmd = db.CreateCommand();
        cmd.CommandText = """
            PRAGMA journal_mode = WAL;
            CREATE TABLE IF NOT EXISTS Settlements (
                EndToEndId TEXT PRIMARY KEY, Pagador TEXT NOT NULL, Recebedor TEXT NOT NULL,
                ValorCentavos INTEGER NOT NULL CHECK (ValorCentavos > 0),
                Status TEXT NOT NULL CHECK (Status IN ('liquidado','rejeitado')),
                OriginalEndToEndId TEXT
            );
            CREATE INDEX IF NOT EXISTS IX_Settlements_Original ON Settlements(OriginalEndToEndId, Status);
            CREATE TABLE IF NOT EXISTS ReceiverRules (
                Recebedor TEXT PRIMARY KEY, Modo TEXT NOT NULL, ConsultasBloqueadas INTEGER NOT NULL
            );
            """;
        cmd.ExecuteNonQuery();
    }

    public Submission Submit(string id, Instruction instruction)
    {
        using var db = Open();
        // An immediate transaction serializes the debit against the refund ceiling,
        // including when two requests reference different refund IDs.
        using var tx = db.BeginTransaction(deferred: false);
        var existing = Find(db, tx, id);
        if (existing is not null)
            return new Submission(existing, LostResponse: false, Conflict: !existing.Matches(instruction));

        var rule = GetRule(db, tx, instruction.Recebedor);
        var rejected = rule.Modo == "rejeitar" || !IsRefundAllowed(db, tx, instruction);
        var settlement = new Settlement(id, instruction.Pagador, instruction.Recebedor,
            instruction.ValorCentavos, rejected ? "rejeitado" : "liquidado", instruction.OriginalEndToEndId);

        using var cmd = db.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = """
            INSERT INTO Settlements(EndToEndId, Pagador, Recebedor, ValorCentavos, Status, OriginalEndToEndId)
            VALUES ($id, $payer, $receiver, $amount, $status, $original)
            """;
        cmd.Parameters.AddWithValue("$id", id);
        cmd.Parameters.AddWithValue("$payer", settlement.Pagador);
        cmd.Parameters.AddWithValue("$receiver", settlement.Recebedor);
        cmd.Parameters.AddWithValue("$amount", settlement.ValorCentavos);
        cmd.Parameters.AddWithValue("$status", settlement.Status);
        cmd.Parameters.AddWithValue("$original", (object?)settlement.OriginalEndToEndId ?? DBNull.Value);
        cmd.ExecuteNonQuery();
        tx.Commit();
        return new Submission(settlement, LostResponse: rule.Modo == "perder_resposta", Conflict: false);
    }

    public Lookup Query(string id)
    {
        using var db = Open();
        using var tx = db.BeginTransaction(deferred: true);
        var entry = Find(db, tx, id);
        var blocked = entry is not null && GetRule(db, tx, entry.Recebedor).ConsultasBloqueadas;
        return new Lookup(entry, blocked);
    }

    public IReadOnlyList<Settlement> Statement()
    {
        using var db = Open();
        using var cmd = db.CreateCommand();
        cmd.CommandText = $"SELECT {Columns} FROM Settlements WHERE Status = 'liquidado' ORDER BY rowid";
        using var reader = cmd.ExecuteReader();
        var rows = new List<Settlement>();
        while (reader.Read()) rows.Add(Read(reader));
        return rows;
    }

    public void SetRule(string receiver, ReceiverRule rule)
    {
        using var db = Open();
        using var cmd = db.CreateCommand();
        cmd.CommandText = """
            INSERT INTO ReceiverRules(Recebedor, Modo, ConsultasBloqueadas) VALUES ($receiver,$mode,$blocked)
            ON CONFLICT(Recebedor) DO UPDATE SET Modo=excluded.Modo, ConsultasBloqueadas=excluded.ConsultasBloqueadas
            """;
        cmd.Parameters.AddWithValue("$receiver", receiver);
        cmd.Parameters.AddWithValue("$mode", rule.Modo);
        cmd.Parameters.AddWithValue("$blocked", rule.ConsultasBloqueadas);
        cmd.ExecuteNonQuery();
    }

    private SqliteConnection Open()
    {
        var db = new SqliteConnection(_connectionString);
        db.Open();
        return db;
    }

    private static bool IsRefundAllowed(SqliteConnection db, SqliteTransaction tx, Instruction instruction)
    {
        if (instruction.OriginalEndToEndId is null) return true;
        var original = Find(db, tx, instruction.OriginalEndToEndId);
        if (original is null || original.Status != "liquidado" || original.OriginalEndToEndId is not null ||
            original.Pagador != instruction.Recebedor || original.Recebedor != instruction.Pagador) return false;
        using var cmd = db.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = "SELECT COALESCE(SUM(ValorCentavos),0) FROM Settlements WHERE OriginalEndToEndId=$id AND Status='liquidado'";
        cmd.Parameters.AddWithValue("$id", original.EndToEndId);
        long prior = Convert.ToInt64(cmd.ExecuteScalar());
        return instruction.ValorCentavos <= original.ValorCentavos - prior;
    }

    private static ReceiverRule GetRule(SqliteConnection db, SqliteTransaction tx, string receiver)
    {
        using var cmd = db.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = "SELECT Modo, ConsultasBloqueadas FROM ReceiverRules WHERE Recebedor=$receiver";
        cmd.Parameters.AddWithValue("$receiver", receiver);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? new ReceiverRule(reader.GetString(0), reader.GetBoolean(1)) : new ReceiverRule("normal");
    }

    private static Settlement? Find(SqliteConnection db, SqliteTransaction tx, string id)
    {
        using var cmd = db.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = $"SELECT {Columns} FROM Settlements WHERE EndToEndId=$id";
        cmd.Parameters.AddWithValue("$id", id);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Read(reader) : null;
    }

    private static Settlement Read(SqliteDataReader reader) => new(reader.GetString(0), reader.GetString(1),
        reader.GetString(2), reader.GetInt64(3), reader.GetString(4), reader.IsDBNull(5) ? null : reader.GetString(5));
}
