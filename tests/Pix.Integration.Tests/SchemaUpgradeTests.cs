using Microsoft.Data.SqlClient;
using Pix.Domain;
using Xunit;

namespace Pix.Integration.Tests;

public sealed class SchemaUpgradeTests(IsolatedPixDatabase database) : IClassFixture<IsolatedPixDatabase>
{
    [Fact]
    public async Task Volume_anterior_conserva_reserva_lancamento_idempotencia_e_observacoes_do_evento()
    {
        var store = database.Store;
        var payer = await database.SeedAsync();
        var request = new PaymentRequest(payer, "externa", 8000);
        var payment = await store.CreatePaymentAsync("cliente", "legado", request, default);
        var eventId = Guid.NewGuid();
        await store.ApplyResultAsync(eventId, payment.PaymentId, PixRules.Settled, default);

        // All changes are restricted to this fixture's disposable database. Recreate the older volume layout.
        await using (var connection = new SqlConnection(database.ConnectionString))
        {
            await connection.OpenAsync();
            const string downgrade = """
                DROP TABLE dbo.StatementProjection, dbo.PaymentHistory, dbo.PixSchemaVersion;
                ALTER TABLE dbo.Outbox DROP COLUMN TraceParent;
                ALTER TABLE dbo.Payments DROP COLUMN NextProbeAt;
                DECLARE @default sysname = (SELECT c.name FROM sys.default_constraints c
                    JOIN sys.columns col ON col.object_id=c.parent_object_id AND col.column_id=c.parent_column_id
                    WHERE col.object_id=OBJECT_ID('dbo.Payments') AND col.name='ProbeAttempts');
                EXEC(N'ALTER TABLE dbo.Payments DROP CONSTRAINT '+@default);
                ALTER TABLE dbo.Payments DROP COLUMN ProbeAttempts;
                DECLARE @pk sysname=(SELECT name FROM sys.key_constraints WHERE parent_object_id=OBJECT_ID('dbo.Inbox') AND type='PK');
                EXEC(N'ALTER TABLE dbo.Inbox DROP CONSTRAINT '+@pk);
                ALTER TABLE dbo.Inbox ADD PRIMARY KEY(EventId,Status);
                INSERT INTO dbo.Inbox (EventId,PaymentId,Status) VALUES (@event,@payment,'em_conciliacao');
                """;
            using var migration = new SqlCommand(downgrade, connection);
            migration.Parameters.AddWithValue("@event", eventId);
            migration.Parameters.AddWithValue("@payment", payment.PaymentId);
            await migration.ExecuteNonQueryAsync();
        }

        await Task.WhenAll(store.InitializeAsync(default), store.InitializeAsync(default));
        var replay = await store.CreatePaymentAsync("cliente", "legado", request, default);
        Assert.Equal(payment.PaymentId, replay.PaymentId);
        Assert.Equal(8000L, (await store.GetAccountAsync(payer, default))!.DebitadoCentavos);
        Assert.Equal(2, await database.CountAsync("SELECT COUNT(*) FROM dbo.InboxLegacyObservations WHERE PaymentId=@id", payment.PaymentId));
        Assert.Equal(1, await database.CountAsync("SELECT COUNT(*) FROM dbo.Inbox WHERE PaymentId=@id", payment.PaymentId));
        Assert.Single(await store.GetPendingOutboxAsync(10, default));
        Assert.Equal(PixRules.Settled, Assert.Single(await store.GetHistoryAsync(payment.PaymentId, default)).Status);
        Assert.False(await store.ApplyResultAsync(eventId, payment.PaymentId, PixRules.Settled, default));
    }
}
