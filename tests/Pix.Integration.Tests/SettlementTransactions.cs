using Microsoft.Data.SqlClient;
using Pix.Domain;
using Xunit;

namespace Pix.Integration.Tests;

[Trait("Layer", "Integration")]
public sealed class SettlementTransactions(IsolatedPixDatabase db) : IClassFixture<IsolatedPixDatabase>
{
    private static readonly CancellationToken Ct = CancellationToken.None;

    [Fact]
    public async Task Repeated_operation_creates_one_reservation_and_one_publishable_event_after_reopening_store()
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
        Assert.Equal(2000L, account.AvailableCents);
        Assert.Equal(8000L, account.ReservedCents);
    }

    [Fact]
    public async Task Redelivery_after_commit_and_equivalent_confirmations_have_one_financial_effect()
    {
        var payer = await db.SeedAsync();
        var payment = await db.Store.CreatePaymentAsync(payer, "original", new PaymentRequest(payer, "dest-it", 8000), Ct);
        var eventId = Guid.NewGuid();
        await db.Store.ApplyResultAsync(eventId, payment.PaymentId, "settled", Ct);
        // This store has no in-memory history of the preceding commit. Simulate loss of its ACK.
        var recovered = new Pix.Psp.PixStore(db.ConnectionString);
        var duplicate = await recovered.ApplyResultAsync(eventId, payment.PaymentId, "settled", Ct);
        Assert.False(duplicate);
        await Task.WhenAll(Enumerable.Range(0, 4)
            .Select(_ => recovered.ApplyResultAsync(Guid.NewGuid(), payment.PaymentId, "settled", Ct)));
        Assert.Equal(1L, await db.CountAsync("SELECT COUNT(*) FROM dbo.Ledger WHERE PaymentId=@id AND Kind='debito'", payment.PaymentId));
        var account = await recovered.GetAccountAsync(payer, Ct);
        Assert.NotNull(account);
        Assert.Equal(2000L, account.AvailableCents);
        Assert.Equal(0L, account.ReservedCents);
        Assert.Equal(8000L, account.DebitedCents);
    }

    [Fact]
    public async Task Outbox_write_failure_rolls_back_reservation_and_allows_retry_with_same_key()
    {
        var payer = await db.SeedAsync();
        var request = new PaymentRequest(payer, "outbox-unavailable", 8000);
        await using var dbAdmin = new SqlConnection(db.ConnectionString);
        await dbAdmin.OpenAsync();
        const string fault = """
            CREATE TRIGGER dbo.QaAbortOutbox ON dbo.Outbox AFTER INSERT AS
            BEGIN
                IF EXISTS (SELECT 1 FROM inserted i JOIN dbo.Payments p ON p.PaymentId=i.PaymentId
                           WHERE p.Recebedor=N'outbox-unavailable')
                    THROW 51991, 'qa-outbox-write-interrupted', 1;
            END
            """;
        await using (var trigger = new SqlCommand(fault, dbAdmin)) await trigger.ExecuteNonQueryAsync();
        try
        {
            var failure = await Assert.ThrowsAsync<SqlException>(() => db.Store.CreatePaymentAsync(payer, "order", request, Ct));
            Assert.Contains(failure.Errors.Cast<SqlError>(), e => e.Number == 51991);
            Assert.Null(await db.Store.FindCommandAsync(payer, "order", Ct));
            var account = await db.Store.GetAccountAsync(payer, Ct);
            Assert.NotNull(account);
            Assert.Equal(10000L, account.AvailableCents);
            Assert.Equal(0L, account.ReservedCents);
        }
        finally
        {
            await using var restore = new SqlCommand("DROP TRIGGER dbo.QaAbortOutbox", dbAdmin);
            await restore.ExecuteNonQueryAsync();
        }
        var payment = await db.Store.CreatePaymentAsync(payer, "order", request, Ct);
        Assert.Equal(1L, await db.CountAsync("SELECT COUNT(*) FROM dbo.Outbox WHERE PaymentId=@id", payment.PaymentId));
    }

    [Fact]
    public async Task Concurrent_reservations_for_distinct_intents_do_not_spend_the_same_balance()
    {
        var payer = await db.SeedAsync();
        var command = new PaymentRequest(payer, "concurrent-reservation", 8000);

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
        Assert.Equal(new[] { "accepted", "insufficient_funds" }, results.Order());
        var account = await db.Store.GetAccountAsync(payer, Ct);
        Assert.NotNull(account);
        Assert.Equal(2000L, account.AvailableCents);
        Assert.Equal(8000L, account.ReservedCents);
    }

    [Fact]
    public async Task Delayed_projection_catches_up_with_ledger_by_version_without_another_financial_submission()
    {
        var payer = await db.SeedAsync();
        var payment = await db.Store.CreatePaymentAsync(payer, "projection", new PaymentRequest(payer, "dest-it", 8000), Ct);
        await db.Store.ApplyResultAsync(Guid.NewGuid(), payment.PaymentId, "settled", Ct);
        var before = await db.Store.GetAccountAsync(payer, Ct);
        Assert.NotNull(before);
        Assert.Equal(8000L, before.DebitedCents);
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
        Assert.Equal("settled", line.Status);
        Assert.Equal(2L, (long)line.Version);
        var history = await db.Store.GetHistoryAsync(payment.PaymentId, Ct);
        Assert.Equal(new[] { "accepted", "settled" }, history.Select(item => item.Status));
        Assert.Equal(1L, await db.CountAsync("SELECT COUNT(*) FROM dbo.Outbox WHERE PaymentId=@id", payment.PaymentId));
        Assert.Equal(1L, await db.CountAsync("SELECT COUNT(*) FROM dbo.Ledger WHERE PaymentId=@id AND Kind='debito'", payment.PaymentId));
    }

    [Fact]
    public async Task Event_identity_cannot_be_assigned_to_another_payment_with_a_different_state()
    {
        var payer = await db.SeedAsync(20000);
        var first = await db.Store.CreatePaymentAsync(payer, "A", new PaymentRequest(payer, "dest-a", 8000), Ct);
        var second = await db.Store.CreatePaymentAsync(payer, "B", new PaymentRequest(payer, "dest-b", 8000), Ct);
        var eventId = Guid.NewGuid();
        await db.Store.ApplyResultAsync(eventId, first.PaymentId, "reconciling", Ct);
        var conflict = await Assert.ThrowsAsync<PixRuleException>(
            () => db.Store.ApplyResultAsync(eventId, second.PaymentId, "settled", Ct));
        Assert.Equal("conflicting_event", conflict.Code);
        Assert.Equal("accepted", (await db.Store.GetPaymentAsync(second.PaymentId, Ct))!.Status);
        Assert.Equal(0L, await db.CountAsync("SELECT COUNT(*) FROM dbo.Ledger WHERE PaymentId=@id", second.PaymentId));

        // The same first command can later receive a terminal answer; a delayed unknown never reopens it.
        Assert.True(await db.Store.ApplyResultAsync(eventId, first.PaymentId, "settled", Ct));
        Assert.False(await db.Store.ApplyResultAsync(Guid.NewGuid(), first.PaymentId, "reconciling", Ct));
        Assert.Equal("settled", (await db.Store.GetPaymentAsync(first.PaymentId, Ct))!.Status);
        var contradictory = await Assert.ThrowsAsync<PixRuleException>(
            () => db.Store.ApplyResultAsync(Guid.NewGuid(), first.PaymentId, "rejected", Ct));
        Assert.Equal("conflicting_result", contradictory.Code);
        var account = await db.Store.GetAccountAsync(payer, Ct);
        Assert.NotNull(account);
        Assert.Equal(4000L, account.AvailableCents);
        Assert.Equal(8000L, account.ReservedCents);
        Assert.Equal(8000L, account.DebitedCents);
    }
}
