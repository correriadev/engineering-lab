using System.Data;
using Microsoft.Data.SqlClient;
using Pix.Domain;

namespace Pix.Psp;

public sealed record HistoryItem(Guid PaymentId, int Version, string Status, string AccountId, string Kind,
    long AmountCents, DateTimeOffset RecordedAt);

public sealed partial class PixStore
{
    private static readonly string ProjectSql = ReadSql("ProjectBatch");

    public async Task<int> ProjectBatchAsync(int limit, CancellationToken token)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(limit);
        await using var connection = await OpenAsync(token);
        using var command = new SqlCommand(ProjectSql, connection);
        command.Parameters.Add("@limit", SqlDbType.Int).Value = limit;
        return (int)(await command.ExecuteScalarAsync(token))!;
    }

    public async Task<IReadOnlyList<HistoryItem>> GetHistoryAsync(Guid paymentId, CancellationToken token)
    {
        const string sql = """
            SELECT PaymentId,Version,Status,AccountId,Kind,AmountCents,RecordedAt
            FROM dbo.PaymentHistory WHERE PaymentId=@id ORDER BY Version
            """;
        await using var connection = await OpenAsync(token);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = paymentId;
        return await ReadHistoryAsync(command, token);
    }

    public async Task<IReadOnlyList<HistoryItem>> GetStatementAsync(string accountId, CancellationToken token)
    {
        PixRules.RequireIdentifier(accountId, 100);
        const string sql = """
            SELECT PaymentId,Version,Status,AccountId,Kind,AmountCents,RecordedAt
            FROM dbo.StatementProjection WHERE AccountId=@accountId ORDER BY RecordedAt,PaymentId
            """;
        await using var connection = await OpenAsync(token);
        using var command = new SqlCommand(sql, connection);
        AddString(command, "@accountId", accountId, 100);
        return await ReadHistoryAsync(command, token);
    }

    private static async Task<IReadOnlyList<HistoryItem>> ReadHistoryAsync(SqlCommand command, CancellationToken token)
    {
        var entries = new List<HistoryItem>();
        await using var reader = await command.ExecuteReaderAsync(token);
        while (await reader.ReadAsync(token))
            entries.Add(new HistoryItem(reader.GetGuid(0), reader.GetInt32(1), PixRules.FromStoredStatus(reader.GetString(2)),
                reader.GetString(3), reader.GetString(4) switch { "pagamento" => "payment", "devolucao" => "refund", var kind => kind }, reader.GetInt64(5), DateTime.SpecifyKind(reader.GetDateTime(6), DateTimeKind.Utc)));
        return entries;
    }
}

internal sealed class StatementProjector(PixStore store, ILogger<StatementProjector> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                if (await store.ProjectBatchAsync(100, stoppingToken) > 0)
                    continue;
            }
            catch (SqlException error)
            {
                logger.LogWarning(error, "Statement projection interrupted; resuming from persisted versions");
            }
            await Task.Delay(TimeSpan.FromMilliseconds(500), stoppingToken);
        }
    }
}
