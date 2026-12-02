using System.Data;
using System.Diagnostics;
using Microsoft.Data.SqlClient;
using Pix.Domain;

namespace Pix.Psp;

public sealed record OutboxEntry(Guid EventId, Guid PaymentId, string EndToEndId, string Payer, string Receiver, long AmountCents)
{
    public string? OriginalEndToEndId { get; init; }
    public string? TraceParent { get; init; }
}
public sealed record Account(string AccountId, long AvailableCents, long ReservedCents, long DebitedCents, long RefundedCents);

public sealed partial class PixStore(string connectionString)
{
    private const string PaymentSelect = """
        p.PaymentId,p.EndToEndId,p.Pagador,p.Recebedor,p.ValorCentavos,p.Status,original.EndToEndId,p.PixKey
        """;
    private const string PaymentFrom = """
        FROM dbo.Payments p LEFT JOIN dbo.Payments original ON original.PaymentId = p.OriginalPaymentId
        """;
    private static readonly string InitializeSql = ReadSql("Initialize");
    private static readonly string CreateSql = ReadSql("CreatePayment");
    private static readonly string ApplySql = ReadSql("ApplyResult");

    private static string ReadSql(string name)
    {
        using var stream = typeof(PixStore).Assembly.GetManifestResourceStream($"Pix.Psp.Sql.{name}.sql")
            ?? throw new InvalidOperationException($"Missing embedded SQL script: {name}");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    private async Task<SqlConnection> OpenAsync(CancellationToken token)
    {
        var connection = new SqlConnection(connectionString);
        try
        {
            await connection.OpenAsync(token);
            return connection;
        }
        catch
        {
            await connection.DisposeAsync();
            throw;
        }
    }

    public async Task<bool> IsReadyAsync(CancellationToken token)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
        timeout.CancelAfter(TimeSpan.FromSeconds(2));
        try
        {
            await using var connection = await OpenAsync(timeout.Token);
            using var command = new SqlCommand("SELECT TOP (0) PaymentId FROM dbo.Outbox", connection);
            await command.ExecuteScalarAsync(timeout.Token);
            return true;
        }
        catch (SqlException) { return false; }
        catch (OperationCanceledException) when (!token.IsCancellationRequested) { return false; }
    }

    public async Task InitializeAsync(CancellationToken token)
    {
        await using var connection = await OpenAsync(token);
        using var command = new SqlCommand(InitializeSql, connection);
        await command.ExecuteNonQueryAsync(token);
    }

    public Task<Payment> CreatePaymentAsync(string clientId, string idempotencyKey, PaymentRequest request, CancellationToken token)
    {
        request.Validate();
        return CreateAsync(clientId, idempotencyKey, request.Payer, request.Receiver, request.AmountCents, null, request.PixKey, null, token);
    }

    public Task<Payment> CreateRefundAsync(string clientId, string idempotencyKey, Guid originalPaymentId, long amountCents, string receiverAccount, CancellationToken token)
    {
        PixRules.RequirePositive(amountCents);
        PixRules.RequireIdentifier(receiverAccount,100);
        return CreateAsync(clientId, idempotencyKey, null, null, amountCents, originalPaymentId, null, receiverAccount, token);
    }

    private async Task<Payment> CreateAsync(string clientId, string key, string? payer, string? receiver, long amount,
        Guid? originalId, string? pixKey, string? receiverAccount, CancellationToken token)
    {
        PixRules.RequireIdentifier(clientId, 100);
        PixRules.RequireIdentifier(key, 128);
        var id = Guid.NewGuid();
        await using var connection = await OpenAsync(token);
        using var command = new SqlCommand(CreateSql, connection);
        // Persist only the W3C context for this original command. A replay retains the first trace.
        using var commandSpan = Activity.Current?.IdFormat == ActivityIdFormat.W3C
            ? null : new Activity("pix.accept").SetIdFormat(ActivityIdFormat.W3C).Start();
        command.Parameters.Add("@traceParent", SqlDbType.VarChar, 55).Value = Activity.Current!.Id!;
        AddString(command, "@clientId", clientId, 100);
        AddString(command, "@key", key, 128);
        AddString(command, "@payer", payer, 100);
        AddString(command, "@receiver", receiver, 100);
        AddString(command, "@pixKey", pixKey, 128);
        AddString(command, "@receiverAccount", receiverAccount, 100);
        command.Parameters.Add("@amount", SqlDbType.BigInt).Value = amount;
        command.Parameters.Add("@originalId", SqlDbType.UniqueIdentifier).Value = (object?)originalId ?? DBNull.Value;
        command.Parameters.Add("@paymentId", SqlDbType.UniqueIdentifier).Value = id;
        // Synthetic identifier for the lab participant; stable across every transport retry.
        command.Parameters.Add("@e2e", SqlDbType.Char, 32).Value = "E" + id.ToString("N")[1..].ToUpperInvariant();
        var saved = (Guid)(await ExecuteScalarAsync(command, token))!;
        return await ReadPaymentAsync(connection, saved, token) ?? throw new InvalidOperationException("Committed payment is missing.");
    }

    public async Task<Payment?> FindCommandAsync(string clientId, string idempotencyKey, CancellationToken token)
    {
        PixRules.RequireIdentifier(clientId, 100);
        PixRules.RequireIdentifier(idempotencyKey, 128);
        await using var connection = await OpenAsync(token);
        using var command = new SqlCommand($"SELECT {PaymentSelect} {PaymentFrom} WHERE p.ClientId=@client AND p.OperationScope='iniciar' AND p.IdempotencyKey=@key", connection);
        AddString(command, "@client", clientId, 100);
        AddString(command, "@key", idempotencyKey, 128);
        await using var reader = await command.ExecuteReaderAsync(token);
        return await reader.ReadAsync(token) ? ReadPayment(reader) : null;
    }

    public async Task<Payment?> GetPaymentAsync(Guid paymentId, CancellationToken token)
    {
        await using var connection = await OpenAsync(token);
        return await ReadPaymentAsync(connection, paymentId, token);
    }

    private static async Task<Payment?> ReadPaymentAsync(SqlConnection connection, Guid id, CancellationToken token)
    {
        using var command = new SqlCommand($"SELECT {PaymentSelect} {PaymentFrom} WHERE p.PaymentId=@id", connection);
        command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = id;
        await using var reader = await command.ExecuteReaderAsync(token);
        return await reader.ReadAsync(token) ? ReadPayment(reader) : null;
    }

    private static Payment ReadPayment(SqlDataReader reader) =>
        new Payment(reader.GetGuid(0), reader.GetString(1), reader.GetString(2), reader.GetString(3), reader.GetInt64(4), PixRules.FromStoredStatus(reader.GetString(5)))
        {
            OriginalEndToEndId = reader.IsDBNull(6) ? null : reader.GetString(6),
            PixKey = reader.IsDBNull(7) ? null : reader.GetString(7)
        };

    public async Task<Account?> GetAccountAsync(string accountId, CancellationToken token)
    {
        PixRules.RequireIdentifier(accountId, 100);
        await using var connection = await OpenAsync(token);
        const string sql = """
            SELECT a.AccountId,a.AvailableCents,a.ReservedCents,
              COALESCE(SUM(CASE WHEN l.Kind='debito' THEN l.AmountCents ELSE CONVERT(bigint,0) END),0),
              COALESCE(SUM(CASE WHEN l.Kind='devolucao' THEN l.AmountCents ELSE CONVERT(bigint,0) END),0)
            FROM dbo.Accounts a WITH (HOLDLOCK) LEFT JOIN dbo.Ledger l WITH (HOLDLOCK) ON l.AccountId=a.AccountId
            WHERE a.AccountId=@id GROUP BY a.AccountId,a.AvailableCents,a.ReservedCents
            """;
        using var command = new SqlCommand(sql, connection);
        AddString(command, "@id", accountId, 100);
        await using var reader = await command.ExecuteReaderAsync(token);
        return await reader.ReadAsync(token)
            ? new Account(reader.GetString(0), reader.GetInt64(1), reader.GetInt64(2), reader.GetInt64(3), reader.GetInt64(4))
            : null;
    }

    public async Task<IReadOnlyList<OutboxEntry>> GetPendingOutboxAsync(int limit, CancellationToken token)
    {
        await using var connection = await OpenAsync(token);
        const string sql = """
            SELECT TOP (@limit) o.EventId,p.PaymentId,p.EndToEndId,p.Pagador,p.Recebedor,p.ValorCentavos,original.EndToEndId,o.TraceParent
            FROM dbo.Outbox o JOIN dbo.Payments p ON p.PaymentId=o.PaymentId
            LEFT JOIN dbo.Payments original ON original.PaymentId=p.OriginalPaymentId
            WHERE o.PublishedAt IS NULL ORDER BY o.CreatedAt,o.EventId
            """;
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@limit", SqlDbType.Int).Value = limit;
        var entries = new List<OutboxEntry>();
        await using var reader = await command.ExecuteReaderAsync(token);
        while (await reader.ReadAsync(token))
            entries.Add(new OutboxEntry(reader.GetGuid(0), reader.GetGuid(1), reader.GetString(2), reader.GetString(3), reader.GetString(4), reader.GetInt64(5))
            {
                OriginalEndToEndId = reader.IsDBNull(6) ? null : reader.GetString(6),
                TraceParent = reader.IsDBNull(7) ? null : reader.GetString(7)
            });
        return entries;
    }

    public async Task<Guid?> GetOutboxPaymentIdAsync(Guid eventId, CancellationToken token)
    {
        await using var connection = await OpenAsync(token);
        using var command = new SqlCommand("SELECT PaymentId FROM dbo.Outbox WHERE EventId=@id", connection);
        command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = eventId;
        return (Guid?)await command.ExecuteScalarAsync(token);
    }

    public async Task MarkPublishedAsync(Guid eventId, CancellationToken token)
    {
        await using var connection = await OpenAsync(token);
        using var command = new SqlCommand("UPDATE dbo.Outbox SET PublishedAt=SYSUTCDATETIME() WHERE EventId=@id AND PublishedAt IS NULL", connection);
        command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = eventId;
        await command.ExecuteNonQueryAsync(token);
    }

    public Task<IReadOnlyList<Payment>> GetUnresolvedAsync(int limit, CancellationToken token) => GetUnresolvedAsync(limit, null, token);

    public async Task<IReadOnlyList<Payment>> GetUnresolvedAsync(int limit, Guid? afterPaymentId, CancellationToken token)
    {
        await using var connection = await OpenAsync(token);
        using var command = new SqlCommand($"SELECT TOP (@limit) {PaymentSelect} {PaymentFrom} WHERE p.Status='em_conciliacao' AND (p.NextProbeAt IS NULL OR p.NextProbeAt <= SYSUTCDATETIME()) AND (@after IS NULL OR p.PaymentId>@after) ORDER BY p.PaymentId", connection);
        command.Parameters.Add("@limit", SqlDbType.Int).Value = limit;
        command.Parameters.Add("@after", SqlDbType.UniqueIdentifier).Value = (object?)afterPaymentId ?? DBNull.Value;
        var payments = new List<Payment>();
        await using var reader = await command.ExecuteReaderAsync(token);
        while (await reader.ReadAsync(token)) payments.Add(ReadPayment(reader));
        return payments;
    }

    public async Task<bool> TryClaimReconciliationAsync(Guid paymentId, CancellationToken token)
    {
        // The due date lives in SQL so concurrent workers and restarts share the same retry budget.
        const string sql = """
            UPDATE dbo.Payments
            SET NextProbeAt=DATEADD(second, CASE ProbeAttempts WHEN 0 THEN 1 WHEN 1 THEN 2
                WHEN 2 THEN 4 WHEN 3 THEN 8 WHEN 4 THEN 16 ELSE 30 END, SYSUTCDATETIME()),
                ProbeAttempts=CASE WHEN ProbeAttempts < 5 THEN ProbeAttempts+1 ELSE 5 END
            WHERE PaymentId=@id AND Status='em_conciliacao' AND (NextProbeAt IS NULL OR NextProbeAt <= SYSUTCDATETIME())
            """;
        await using var connection = await OpenAsync(token);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = paymentId;
        return await command.ExecuteNonQueryAsync(token) == 1;
    }

    public async Task<IAsyncDisposable?> TryAcquireReconciliationLockAsync(Guid paymentId, CancellationToken token)
    {
        // A session lock remains held throughout the HTTP call, even after NextProbeAt is due.
        // Disabling pooling ensures disposing the lease closes the session and releases its lock.
        var settings = new SqlConnectionStringBuilder(connectionString) { Pooling = false };
        var connection = new SqlConnection(settings.ConnectionString);
        try
        {
            await connection.OpenAsync(token);
            using var command = new SqlCommand("""
                DECLARE @result int;
                EXEC @result = sys.sp_getapplock @Resource=@resource, @LockMode='Exclusive',
                    @LockOwner='Session', @LockTimeout=0;
                SELECT @result;
                """, connection);
            command.Parameters.Add("@resource", SqlDbType.NVarChar, 255).Value = $"pix.reconcile.{paymentId:D}";
            if ((int)(await command.ExecuteScalarAsync(token))! >= 0)
                return connection;
            await connection.DisposeAsync();
            return null;
        }
        catch
        {
            await connection.DisposeAsync();
            throw;
        }
    }

    public async Task<bool> ApplyResultAsync(Guid eventId, Guid paymentId, string status, CancellationToken token)
    {
        PixRules.RequireResult(status);
        await using var connection = await OpenAsync(token);
        using var command = new SqlCommand(ApplySql, connection);
        command.Parameters.Add("@eventId", SqlDbType.UniqueIdentifier).Value = eventId;
        command.Parameters.Add("@paymentId", SqlDbType.UniqueIdentifier).Value = paymentId;
        command.Parameters.Add("@status", SqlDbType.VarChar, 20).Value = PixRules.ToStoredStatus(status);
        return (bool)(await ExecuteScalarAsync(command, token))!;
    }

    private static void AddString(SqlCommand command, string name, string? value, int size) =>
        command.Parameters.Add(name, SqlDbType.NVarChar, size).Value = (object?)value ?? DBNull.Value;

    private static async Task<object?> ExecuteScalarAsync(SqlCommand command, CancellationToken token)
    {
        try
        {
            return await command.ExecuteScalarAsync(token);
        }
        catch (SqlException error) when (error.Number is >= 51001 and <= 51012)
        {
            throw new PixRuleException(error.Message.Split('\n')[0].Trim());
        }
    }
}
