using Microsoft.Data.SqlClient;
using Pix.Domain;
using Xunit;

namespace Pix.Integration.Tests;

[Trait("Layer", "Integration")]
public sealed class SettlementTransactions(IsolatedPixDatabase db) : IClassFixture<IsolatedPixDatabase>
{
    private static readonly CancellationToken Ct = CancellationToken.None;

    [Fact]
    public async Task Operacao_repetida_produz_uma_reserva_e_apenas_um_evento_publicavel_apos_reabrir_o_store()
    {
        var payer = await db.SeedAsync();
        var request = new PaymentRequest(payer, "dest-it", 8000);
        var original = await db.Store.CreatePaymentAsync(payer, "key", request, Ct);
        var fresh = new Pix.Psp.PixStore(db.ConnectionString);
        var retries = await Task.WhenAll(Enumerable.Range(0, 6)
            .Select(_ => fresh.CreatePaymentAsync(payer, "key", request, Ct)));
        Assert.All(retries, result => Assert.Equal(original.PaymentId, result.PaymentId));
        Assert.Equal(1L, await db.CountAsync("SELECT COUNT(*) FROM dbo.Outbox WHERE PaymentId=@id AND PublishedAt IS NULL", original.PaymentId));
        var account = await fresh.GetAccountAsync(payer, Ct);
        Assert.NotNull(account);
        Assert.Equal(2000L, account.DisponivelCentavos);
        Assert.Equal(8000L, account.ReservadoCentavos);
    }

    [Fact]
    public async Task Reentrega_depois_do_commit_e_confirmacoes_equivalentes_tem_um_unico_efeito_financeiro()
    {
        var payer = await db.SeedAsync();
        var payment = await db.Store.CreatePaymentAsync(payer, "original", new PaymentRequest(payer, "dest-it", 8000), Ct);
        var eventId = Guid.NewGuid();
        await db.Store.ApplyResultAsync(eventId, payment.PaymentId, "liquidado", Ct);
        // This store has no in-memory history of the preceding commit. Simulate loss of its ACK.
        var recovered = new Pix.Psp.PixStore(db.ConnectionString);
        var duplicate = await recovered.ApplyResultAsync(eventId, payment.PaymentId, "liquidado", Ct);
        Assert.False(duplicate);
        await Task.WhenAll(Enumerable.Range(0, 4)
            .Select(_ => recovered.ApplyResultAsync(Guid.NewGuid(), payment.PaymentId, "liquidado", Ct)));
        Assert.Equal(1L, await db.CountAsync("SELECT COUNT(*) FROM dbo.Ledger WHERE PaymentId=@id AND Kind='debito'", payment.PaymentId));
        var account = await recovered.GetAccountAsync(payer, Ct);
        Assert.NotNull(account);
        Assert.Equal(2000L, account.DisponivelCentavos);
        Assert.Equal(0L, account.ReservadoCentavos);
        Assert.Equal(8000L, account.DebitadoCentavos);
    }

    [Fact]
    public async Task Falha_de_gravacao_da_outbox_desfaz_reserva_e_permite_repetir_a_mesma_chave()
    {
        var payer = await db.SeedAsync();
        var request = new PaymentRequest(payer, "outbox-indisponivel", 8000);
        await using var dbAdmin = new SqlConnection(db.ConnectionString);
        await dbAdmin.OpenAsync();
        const string fault = """
            CREATE TRIGGER dbo.QaAbortOutbox ON dbo.Outbox AFTER INSERT AS
            BEGIN
                IF EXISTS (SELECT 1 FROM inserted i JOIN dbo.Payments p ON p.PaymentId=i.PaymentId
                           WHERE p.Recebedor=N'outbox-indisponivel')
                    THROW 51991, 'qa-outbox-gravacao-interrompida', 1;
            END
            """;
        await using (var trigger = new SqlCommand(fault, dbAdmin)) await trigger.ExecuteNonQueryAsync();
        try
        {
            var failure = await Assert.ThrowsAsync<SqlException>(() => db.Store.CreatePaymentAsync(payer, "pedido", request, Ct));
            Assert.Contains(failure.Errors.Cast<SqlError>(), e => e.Number == 51991);
            Assert.Null(await db.Store.FindCommandAsync(payer, "pedido", Ct));
            var account = await db.Store.GetAccountAsync(payer, Ct);
            Assert.NotNull(account);
            Assert.Equal(10000L, account.DisponivelCentavos);
            Assert.Equal(0L, account.ReservadoCentavos);
        }
        finally
        {
            await using var restore = new SqlCommand("DROP TRIGGER dbo.QaAbortOutbox", dbAdmin);
            await restore.ExecuteNonQueryAsync();
        }
        var payment = await db.Store.CreatePaymentAsync(payer, "pedido", request, Ct);
        Assert.Equal(1L, await db.CountAsync("SELECT COUNT(*) FROM dbo.Outbox WHERE PaymentId=@id", payment.PaymentId));
    }

    [Fact]
    public async Task Reservas_concorrentes_de_intencoes_distintas_nao_gastam_o_mesmo_saldo()
    {
        var payer = await db.SeedAsync();
        var command = new PaymentRequest(payer, "reserva-concorrente", 8000);

        async Task<string> TryReserve(string key)
        {
            try
            {
                return (await db.Store.CreatePaymentAsync(payer, key, command, Ct)).Status;
            }
            catch (PixRuleException error)
            {
                return error.Code;
            }
        }

        var results = await Task.WhenAll(TryReserve("a"), TryReserve("b"));
        Assert.Equal(new[] { "aceito", "saldo_insuficiente" }, results.Order());
        var account = await db.Store.GetAccountAsync(payer, Ct);
        Assert.NotNull(account);
        Assert.Equal(2000L, account.DisponivelCentavos);
        Assert.Equal(8000L, account.ReservadoCentavos);
    }

    [Fact]
    public async Task Projecao_atrasada_alcanca_o_razao_por_versao_sem_outro_envio_financeiro()
    {
        var payer = await db.SeedAsync();
        var payment = await db.Store.CreatePaymentAsync(payer, "projecao", new PaymentRequest(payer, "dest-it", 8000), Ct);
        await db.Store.ApplyResultAsync(Guid.NewGuid(), payment.PaymentId, "liquidado", Ct);
        var before = await db.Store.GetAccountAsync(payer, Ct);
        Assert.NotNull(before);
        Assert.Equal(8000L, before.DebitadoCentavos);
        Assert.Empty(await db.Store.GetStatementAsync(payer, Ct));

        int batch;
        int processed = 0;
        do
        {
            batch = await db.Store.ProjectBatchAsync(100, Ct);
            processed += batch;
            Assert.InRange(processed, 0, 1000);
        } while (batch > 0);

        var line = Assert.Single(await db.Store.GetStatementAsync(payer, Ct));
        Assert.Equal("liquidado", line.Status);
        Assert.Equal(2L, (long)line.Version);
        var history = await db.Store.GetHistoryAsync(payment.PaymentId, Ct);
        Assert.Equal(new[] { "aceito", "liquidado" }, history.Select(item => item.Status));
        Assert.Equal(1L, await db.CountAsync("SELECT COUNT(*) FROM dbo.Outbox WHERE PaymentId=@id", payment.PaymentId));
        Assert.Equal(1L, await db.CountAsync("SELECT COUNT(*) FROM dbo.Ledger WHERE PaymentId=@id AND Kind='debito'", payment.PaymentId));
    }

    [Fact]
    public async Task Uma_identidade_de_evento_nao_pode_ser_atribuida_a_outro_pagamento_com_estado_diferente()
    {
        var payer = await db.SeedAsync(20000);
        var first = await db.Store.CreatePaymentAsync(payer, "A", new PaymentRequest(payer, "dest-a", 8000), Ct);
        var second = await db.Store.CreatePaymentAsync(payer, "B", new PaymentRequest(payer, "dest-b", 8000), Ct);
        var eventId = Guid.NewGuid();
        await db.Store.ApplyResultAsync(eventId, first.PaymentId, "em_conciliacao", Ct);
        var conflict = await Assert.ThrowsAsync<PixRuleException>(
            () => db.Store.ApplyResultAsync(eventId, second.PaymentId, "liquidado", Ct));
        Assert.Equal("evento_conflitante", conflict.Code);
        Assert.Equal("aceito", (await db.Store.GetPaymentAsync(second.PaymentId, Ct))!.Status);
        Assert.Equal(0L, await db.CountAsync("SELECT COUNT(*) FROM dbo.Ledger WHERE PaymentId=@id", second.PaymentId));

        // The same first command can later receive a terminal answer; a delayed unknown never reopens it.
        Assert.True(await db.Store.ApplyResultAsync(eventId, first.PaymentId, "liquidado", Ct));
        Assert.False(await db.Store.ApplyResultAsync(Guid.NewGuid(), first.PaymentId, "em_conciliacao", Ct));
        Assert.Equal("liquidado", (await db.Store.GetPaymentAsync(first.PaymentId, Ct))!.Status);
        var contradictory = await Assert.ThrowsAsync<PixRuleException>(
            () => db.Store.ApplyResultAsync(Guid.NewGuid(), first.PaymentId, "rejeitado", Ct));
        Assert.Equal("resultado_conflitante", contradictory.Code);
        var account = await db.Store.GetAccountAsync(payer, Ct);
        Assert.NotNull(account);
        Assert.Equal(4000L, account.DisponivelCentavos);
        Assert.Equal(8000L, account.ReservadoCentavos);
        Assert.Equal(8000L, account.DebitadoCentavos);
    }
}
