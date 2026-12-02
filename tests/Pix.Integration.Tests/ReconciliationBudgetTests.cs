using Microsoft.Data.SqlClient;
using Pix.Domain;
using Pix.Psp;
using Xunit;

namespace Pix.Integration.Tests;

[Trait("Layer", "Integration")]
public sealed class ReconciliationBudgetTests(IsolatedPixDatabase db) : IClassFixture<IsolatedPixDatabase>
{
    [Fact]
    public async Task Consulta_em_andamento_mantem_exclusao_mesmo_apos_proximo_prazo()
    {
        var payer = await db.SeedAsync();
        var payment = await db.Store.CreatePaymentAsync(payer, "lease", new PaymentRequest(payer, "rcv", 8000), default);
        await db.Store.ApplyResultAsync(Guid.NewGuid(), payment.PaymentId, "em_conciliacao", default);

        var first = await db.Store.TryAcquireReconciliationLockAsync(payment.PaymentId, default);
        Assert.NotNull(first);
        try
        {
            Assert.True(await db.Store.TryClaimReconciliationAsync(payment.PaymentId, default));
            await using var connection = new SqlConnection(db.ConnectionString);
            await connection.OpenAsync();
            using var expire = new SqlCommand("UPDATE dbo.Payments SET NextProbeAt=DATEADD(second,-1,SYSUTCDATETIME()) WHERE PaymentId=@id", connection);
            expire.Parameters.AddWithValue("@id", payment.PaymentId);
            await expire.ExecuteNonQueryAsync();

            var other = new PixStore(db.ConnectionString);
            Assert.Null(await other.TryAcquireReconciliationLockAsync(payment.PaymentId, default));
        }
        finally
        {
            await first.DisposeAsync();
        }

        await using var recovered = await db.Store.TryAcquireReconciliationLockAsync(payment.PaymentId, default);
        Assert.NotNull(recovered);
        Assert.True(await db.Store.TryClaimReconciliationAsync(payment.PaymentId, default));
    }

    [Fact]
    public async Task Workers_e_reinicios_compartilham_o_mesmo_orcamento_de_consulta()
    {
        var token = CancellationToken.None;
        var payer = await db.SeedAsync();
        var payment = await db.Store.CreatePaymentAsync(payer, "pendente", new PaymentRequest(payer, "rcv", 8000), token);
        await db.Store.ApplyResultAsync(Guid.NewGuid(), payment.PaymentId, "em_conciliacao", token);
        // A capped interval keeps scheduling variance from expiring a claim during this test.
        await using var dbAdmin = new SqlConnection(db.ConnectionString);
        await dbAdmin.OpenAsync();
        using var cap = new SqlCommand("UPDATE dbo.Payments SET ProbeAttempts=5 WHERE PaymentId=@id", dbAdmin);
        cap.Parameters.AddWithValue("@id", payment.PaymentId);
        await cap.ExecuteNonQueryAsync();
        var replicas = Enumerable.Range(0, 6).Select(_ => new PixStore(db.ConnectionString)).ToArray();
        var claims = await Task.WhenAll(replicas.Select(worker => worker.TryClaimReconciliationAsync(payment.PaymentId, token)));
        Assert.Single(claims, granted => granted);
        var restarted = new PixStore(db.ConnectionString);
        Assert.False(await restarted.TryClaimReconciliationAsync(payment.PaymentId, token));
        Assert.DoesNotContain(await restarted.GetUnresolvedAsync(32, token), p => p.PaymentId == payment.PaymentId);
        Assert.Equal("em_conciliacao", (await restarted.GetPaymentAsync(payment.PaymentId, token))!.Status);

        using var expire = new SqlCommand("UPDATE dbo.Payments SET NextProbeAt=DATEADD(second,-1,SYSUTCDATETIME()) WHERE PaymentId=@id", dbAdmin);
        expire.Parameters.AddWithValue("@id", payment.PaymentId);
        await expire.ExecuteNonQueryAsync();
        Assert.True(await restarted.TryClaimReconciliationAsync(payment.PaymentId, token));
        await restarted.ApplyResultAsync(Guid.NewGuid(), payment.PaymentId, "liquidado", token);
        Assert.False(await restarted.TryClaimReconciliationAsync(payment.PaymentId, token));
    }
}
