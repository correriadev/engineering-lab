using System.Diagnostics;
using System.Net;
using Xunit;
using Xunit.Abstractions;

namespace Pix.E2E.Tests;

[Trait("Layer", "E2E")]
public sealed class PixJourneys
{
    private readonly ITestOutputHelper output;

    public PixJourneys(ITestOutputHelper output) => this.output = output;

    [Fact]
    public async Task Lost_response_preserves_reservation_and_reconciles_one_80_real_debit()
    {
        using var pix = new PixScenario(output);
        await pix.SeedAsync();
        await pix.RuleAsync("lose_response", blockQueries: true);
        var traceId = ActivityTraceId.CreateRandom().ToHexString();
        var parent = $"00-{traceId}-{ActivitySpanId.CreateRandom().ToHexString()}-01";
        var accepted = await pix.AcceptedAsync("intent-80", 8000, traceParent: parent);
        try
        {
            await pix.WaitForStatusAsync(accepted.PaymentId, "reconciling");
            var external = Assert.Single(await pix.ExternalLedgerAsync());
            Assert.Equal(accepted.EndToEndId, external.EndToEndId);
            Assert.Equal(8000L, external.AmountCents);
            Assert.Equal("settled", external.Status);
            await pix.AssertAccountAsync(2000, 8000, 0);

            // The first response is lost at the participant boundary. These are retries by the payer.
            var retries = await Task.WhenAll(Enumerable.Range(0, 4)
                .Select(_ => pix.AcceptedAsync("intent-80", 8000)));
            Assert.All(retries, retry =>
            {
                Assert.Equal(accepted.PaymentId, retry.PaymentId);
                Assert.Equal(accepted.EndToEndId, retry.EndToEndId);
            });
            await pix.AssertAccountAsync(2000, 8000, 0);
        }
        finally
        {
            await pix.RuleAsync("normal", blockQueries: false);
        }

        await pix.WaitForStatusAsync(accepted.PaymentId, "settled");
        await pix.AssertAccountAsync(2000, 0, 8000);
        await pix.AssertParticipantTraceAsync(traceId);
        var item = Assert.Single(await pix.ExternalLedgerAsync());
        Assert.Equal(accepted.EndToEndId, item.EndToEndId);
        Assert.Equal(pix.Recipient, item.Receiver);
        Assert.Equal(8000L, item.AmountCents);
    }

    [Fact]
    public async Task Concurrent_use_of_the_same_key_reserves_once_and_rejects_different_content()
    {
        using var pix = new PixScenario(output);
        await pix.SeedAsync();
        var attempts = await Task.WhenAll(Enumerable.Range(0, 8)
            .Select(_ => pix.AcceptedAsync("concurrent", 8000)));
        Assert.Single(attempts.Select(p => (p.PaymentId, p.EndToEndId)).Distinct());
        using var conflict = await pix.SubmitAsync("concurrent", 8001);
        Assert.Equal(HttpStatusCode.Conflict, conflict.StatusCode);

        await pix.WaitForStatusAsync(attempts[0].PaymentId, "settled");
        await pix.AssertAccountAsync(2000, 0, 8000);
        Assert.Equal(attempts[0].EndToEndId, Assert.Single(await pix.ExternalLedgerAsync()).EndToEndId);
    }

    [Fact]
    public async Task Two_legitimate_intents_with_same_amount_and_destination_create_two_payments()
    {
        using var pix = new PixScenario(output);
        await pix.SeedAsync(20000);
        var one = await pix.AcceptedAsync("intent-1", 8000);
        var two = await pix.AcceptedAsync("intent-2", 8000);
        Assert.NotEqual(one.PaymentId, two.PaymentId);
        Assert.NotEqual(one.EndToEndId, two.EndToEndId);
        await Task.WhenAll(pix.WaitForStatusAsync(one.PaymentId, "settled"),
            pix.WaitForStatusAsync(two.PaymentId, "settled"));

        await pix.AssertAccountAsync(4000, 0, 16000);
        var ledger = await pix.ExternalLedgerAsync();
        Assert.Equal(new[] { one.EndToEndId, two.EndToEndId }.Order(), ledger.Select(x => x.EndToEndId).Order());
        Assert.All(ledger, item => Assert.Equal(8000L, item.AmountCents));
    }

    [Fact]
    public async Task Definitive_rejection_releases_reservation_without_debit_or_external_settlement()
    {
        using var pix = new PixScenario(output);
        await pix.SeedAsync();
        await pix.RuleAsync("reject", blockQueries: false);
        var payment = await pix.AcceptedAsync("rejection", 8000);
        await pix.WaitForStatusAsync(payment.PaymentId, "rejected");
        await pix.AssertAccountAsync(10000, 0, 0);
        Assert.Empty(await pix.ExternalLedgerAsync());
    }

    [Fact]
    public async Task Worker_reprocesses_delivery_after_commit_without_duplicate_debit()
    {
        using var pix = new PixScenario(output);
        await pix.SeedAsync();
        // This recipient activates the worker's deterministic post-commit, pre-ACK requeue point.
        var payment = await pix.AcceptedAsync("redelivery", 8000, "lab-redelivery");
        await pix.WaitForRedeliveryAsync(payment.PaymentId);
        await pix.WaitForStatusAsync(payment.PaymentId, "settled");
        await pix.AssertAccountAsync(2000, 0, 8000);
        Assert.Equal(payment.EndToEndId, Assert.Single(await pix.ExternalLedgerAsync()).EndToEndId);
    }

    [Fact]
    public async Task Concurrent_refunds_preserve_original_and_do_not_exceed_settled_amount()
    {
        using var pix = new PixScenario(output);
        await pix.SeedAsync();
        var original = await pix.AcceptedAsync("original", 8000);
        await pix.WaitForStatusAsync(original.PaymentId, "settled");

        using var byPayer = await pix.RefundAsync(original.PaymentId, "payer", 4000, pix.Payer);
        Assert.Equal(HttpStatusCode.Forbidden, byPayer.StatusCode);
        using var forged = await pix.RefundAsync(original.PaymentId, "forged", 4000, pix.Payer, pix.Recipient);
        Assert.Equal(HttpStatusCode.Forbidden, forged.StatusCode);
        using var missing = await pix.RefundAsync(original.PaymentId, "no-token", 4000, authorize: false);
        Assert.Equal(HttpStatusCode.Unauthorized, missing.StatusCode);
        using var invalid = await pix.RefundAsync(original.PaymentId, "invalid-token", 4000, tokenOverride: "invalid.token.signature");
        Assert.Equal(HttpStatusCode.Unauthorized, invalid.StatusCode);
        var amounts = new long[] { 6000, 4000 };
        var replies = await Task.WhenAll(amounts.Select(cents => pix.RefundAsync(original.PaymentId, $"refund-{cents}", cents)));
        try
        {
            Assert.Single(replies, reply => reply.StatusCode == HttpStatusCode.Conflict);
            var index = Array.FindIndex(replies, reply => reply.StatusCode == HttpStatusCode.Accepted);
            Assert.InRange(index, 0, replies.Length - 1);
            var accepted = await PixScenario.ReadAsync<Payment>(replies[index]);
            using var repeated = await pix.RefundAsync(original.PaymentId, $"refund-{amounts[index]}", amounts[index]);
            Assert.Equal(HttpStatusCode.Accepted, repeated.StatusCode);
            Assert.Equal(accepted.PaymentId, (await PixScenario.ReadAsync<Payment>(repeated)).PaymentId);
            using var wrongActor = await pix.RefundAsync(original.PaymentId, $"refund-{amounts[index]}", amounts[index], pix.Payer);
            Assert.Equal(HttpStatusCode.Forbidden, wrongActor.StatusCode);
            await pix.WaitForStatusAsync(accepted.PaymentId, "settled");
            await pix.WaitForStatusAsync(original.PaymentId, "settled");
            var ledger = await pix.ExternalLedgerAsync();
            Assert.Equal(2, ledger.Length);
            var refund = Assert.Single(ledger, item => item.OriginalEndToEndId == original.EndToEndId);
            Assert.Equal(accepted.EndToEndId, refund.EndToEndId);
            Assert.Equal(amounts[index], refund.AmountCents);
            Assert.Equal(pix.Payer, refund.Receiver);
            await pix.AssertAccountAsync(2000 + amounts[index], 0, 8000);
        }
        finally
        {
            foreach (var reply in replies) reply.Dispose();
        }
    }
}
