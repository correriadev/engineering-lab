using Microsoft.Data.SqlClient;
using Pix.Domain;
using System.Data;
using Xunit;

namespace Pix.Integration.Tests;

public sealed class LegacyWorkerSchemaUpgradeTests(IsolatedPixDatabase database) : IClassFixture<IsolatedPixDatabase>
{
    [Fact]
    public async Task Worker_anterior_conclui_evento_pendente_apos_a_migracao_da_inbox()
    {
        var payer = await database.SeedAsync();
        var payment = await database.Store.CreatePaymentAsync("legacy", "pending",
            new PaymentRequest(payer, "receiver", 8000), default);
        var eventId = Guid.NewGuid();
        await database.Store.ApplyResultAsync(eventId, payment.PaymentId, "em_conciliacao", default);

        // The fixture is the exact SQL from commit 304d9eb, used by the old worker.
        using var stream = typeof(LegacyWorkerSchemaUpgradeTests).Assembly.GetManifestResourceStream(
            "Pix.Integration.Tests.Fixtures.LegacyApplyResult.sql")!;
        using var reader = new StreamReader(stream);
        var legacySql = await reader.ReadToEndAsync();
        await using var connection = new SqlConnection(database.ConnectionString);
        await connection.OpenAsync();
        using var command = new SqlCommand(legacySql, connection);
        command.Parameters.Add("@eventId", SqlDbType.UniqueIdentifier).Value = eventId;
        command.Parameters.Add("@paymentId", SqlDbType.UniqueIdentifier).Value = payment.PaymentId;
        command.Parameters.Add("@status", SqlDbType.VarChar, 20).Value = "liquidado";

        Assert.True((bool)(await command.ExecuteScalarAsync())!);
        Assert.False((bool)(await command.ExecuteScalarAsync())!);
        Assert.Equal("liquidado", (await database.Store.GetPaymentAsync(payment.PaymentId, default))!.Status);
        Assert.Equal(1L, await database.CountAsync("SELECT COUNT(*) FROM dbo.Inbox WHERE PaymentId=@id", payment.PaymentId));
        Assert.Equal(1L, await database.CountAsync("SELECT COUNT(*) FROM dbo.Ledger WHERE PaymentId=@id AND Kind='debito'", payment.PaymentId));
        var account = await database.Store.GetAccountAsync(payer, default);
        Assert.Equal(2000L, account!.DisponivelCentavos);
        Assert.Equal(0L, account.ReservadoCentavos);
        Assert.Equal(8000L, account.DebitadoCentavos);
    }
}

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
                DROP TRIGGER IF EXISTS dbo.Inbox_CompatibleInsert;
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
