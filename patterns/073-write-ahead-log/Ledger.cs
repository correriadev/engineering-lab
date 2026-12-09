using System.Globalization;
using Microsoft.Data.Sqlite;

namespace InstantPayments.Lessons.Core.Persistence;

public sealed class LedgerConnection : IDisposable
{
    private readonly SqliteConnection connection;
    public int Reads { get; private set; }
    public LedgerConnection(string path)
    {
        connection = new(new SqliteConnectionStringBuilder { DataSource = path, ForeignKeys = true, Pooling = false }.ToString());
        connection.Open();
    }

    public void Initialize() => Execute("""
        CREATE TABLE IF NOT EXISTS wallets(id TEXT PRIMARY KEY, available INTEGER NOT NULL CHECK(available>=0),version INTEGER NOT NULL);
        INSERT OR IGNORE INTO wallets VALUES('A',10000,0);
        CREATE TABLE IF NOT EXISTS payments(id TEXT PRIMARY KEY, party TEXT NOT NULL,cents INTEGER NOT NULL, version INTEGER NOT NULL);
        CREATE TABLE IF NOT EXISTS holds(id TEXT PRIMARY KEY REFERENCES payments(id),cents INTEGER NOT NULL);
        CREATE TABLE IF NOT EXISTS outbox(id TEXT PRIMARY KEY REFERENCES payments(id));
        CREATE TABLE IF NOT EXISTS inbox(event_id TEXT PRIMARY KEY);
        CREATE TABLE IF NOT EXISTS debits(id TEXT PRIMARY KEY,cents INTEGER NOT NULL);
        """);

    public int Execute(string sql, SqliteTransaction? tx = null, params (string Name, object Value)[] args)
    {
        using var cmd = Command(sql, tx, args);
        return cmd.ExecuteNonQuery();
    }
    public List<T> Read<T>(string sql, Func<SqliteDataReader, T> map, params (string Name, object Value)[] args)
    {
        Reads++;
        using var cmd = Command(sql, null, args);
        using var rows = cmd.ExecuteReader();
        var list = new List<T>();
        while (rows.Read()) list.Add(map(rows));
        return list;
    }
    private SqliteCommand Command(string sql, SqliteTransaction? tx, (string Name, object Value)[] args)
    {
        var cmd = connection.CreateCommand();
        cmd.CommandText = sql;
        cmd.Transaction = tx;
        foreach (var (name, value) in args) cmd.Parameters.AddWithValue(name, value);
        return cmd;
    }
    public void Atomic(Action<SqliteTransaction> body)
    {
        using var tx = connection.BeginTransaction();
        body(tx);
        tx.Commit();
    }
    public long Scalar(string sql) => Read(sql, r => r.GetInt64(0)).Single();
    public void Dispose() => connection.Dispose();
}

public sealed record Entry(string Id, string Party, long Cents, long Version);

public sealed class PaymentDao(LedgerConnection db)
{
    public void Add(Entry p, SqliteTransaction? tx = null) => db.Execute(
        "INSERT INTO payments(id,party,cents,version) VALUES($id,$party,$cents,$version)", tx,
        ("$id", p.Id), ("$party", p.Party), ("$cents", p.Cents), ("$version", p.Version));

    public IReadOnlyList<Entry> ByParty(string party, int limit) => limit <= 0 || limit > 100
        ? throw new ArgumentOutOfRangeException(nameof(limit))
        : db.Read("SELECT id,party,cents,version FROM payments WHERE party=$party ORDER BY id LIMIT $n",
            Map, ("$party", party), ("$n", limit));

    public Entry Get(string id) => db.Read(
        "SELECT id,party,cents,version FROM payments WHERE id=$id", Map, ("$id", id)).Single();

    public static Entry Map(SqliteDataReader r) => new(r.GetString(0), r.GetString(1), r.GetInt64(2), r.GetInt64(3));
}

public sealed class LedgerSession(LedgerConnection db)
{
    public PaymentDao Payments { get; } = new(db);
    public void SaveHold(Entry p, Action? afterHold = null)
    {
        db.Atomic(tx =>
        {
            Payments.Add(p, tx);
            db.Execute("INSERT INTO holds VALUES($id,$n)", tx, ("$id", p.Id), ("$n", p.Cents));
            afterHold?.Invoke();
            db.Execute("INSERT INTO outbox VALUES($id)", tx, ("$id", p.Id));
        });
    }
    public void Consume(string eventId, Entry p)
    {
        db.Atomic(tx =>
        {
            var first = db.Execute("INSERT OR IGNORE INTO inbox VALUES($id)", tx, ("$id", eventId));
            if (first == 1) db.Execute("INSERT INTO debits VALUES($id,$cents)", tx, ("$id", p.Id), ("$cents", p.Cents));
        });
    }
}

// Each session gets its own DB connection and factory-scoped DAOs.
public sealed class DaoFactory(string path)
{
    public LedgerConnection Open()
    {
        var db = new LedgerConnection(path);
        db.Initialize();
        return db;
    }
    public LedgerSession For(LedgerConnection db) => new(db);
}

public sealed class FileJournal(string directory)
{
    private string Journal => Path.Combine(directory, "debits.log");
    private string Projection => Path.Combine(directory, "balance.txt");
    public void Append(string id, long cents, Action afterFlush)
    {
        using (var stream = new FileStream(Journal, FileMode.Append, FileAccess.Write, FileShare.Read))
        {
            var row = System.Text.Encoding.UTF8.GetBytes($"{id},{cents.ToString(CultureInfo.InvariantCulture)}\n");
            stream.Write(row);
            stream.Flush(flushToDisk: true);
        }
        afterFlush();
        Recover();
    }
    public long Recover()
    {
        if (!File.Exists(Journal)) return 0;
        var effects = new Dictionary<string, long>();
        foreach (var line in File.ReadLines(Journal))
        {
            var parts = line.Split(',');
            effects.TryAdd(parts[0], long.Parse(parts[1], CultureInfo.InvariantCulture));
        }
        var total = effects.Values.Sum();
        File.WriteAllText(Projection, total.ToString(CultureInfo.InvariantCulture));
        return total;
    }
}
