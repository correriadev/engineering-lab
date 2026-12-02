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
    public async Task Perda_da_resposta_preserva_reserva_e_concilia_um_unico_debito_de_80_reais()
    {
        using var pix = new PixScenario(output);
        await pix.SeedAsync();
        await pix.RuleAsync("perder_resposta", blockQueries: true);
        var traceId = ActivityTraceId.CreateRandom().ToHexString();
        var parent = $"00-{traceId}-{ActivitySpanId.CreateRandom().ToHexString()}-01";
        var accepted = await pix.AcceptedAsync("intencao-80", 8000, traceParent: parent);
        try
        {
            await pix.WaitForStatusAsync(accepted.PaymentId, "em_conciliacao");
            var external = Assert.Single(await pix.ExternalLedgerAsync());
            Assert.Equal(accepted.EndToEndId, external.EndToEndId);
            Assert.Equal(8000L, external.ValorCentavos);
            Assert.Equal("liquidado", external.Status);
            await pix.AssertAccountAsync(2000, 8000, 0);

            // The first response is lost at the participant boundary. These are retries by the payer.
            var retries = await Task.WhenAll(Enumerable.Range(0, 4)
                .Select(_ => pix.AcceptedAsync("intencao-80", 8000)));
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

        await pix.WaitForStatusAsync(accepted.PaymentId, "liquidado");
        await pix.AssertAccountAsync(2000, 0, 8000);
        await pix.AssertParticipantTraceAsync(traceId);
        var item = Assert.Single(await pix.ExternalLedgerAsync());
        Assert.Equal(accepted.EndToEndId, item.EndToEndId);
        Assert.Equal(pix.Recipient, item.Recebedor);
        Assert.Equal(8000L, item.ValorCentavos);
    }

    [Fact]
    public async Task Mesma_chave_concorrente_reserva_uma_vez_e_rejeita_conteudo_divergente()
    {
        using var pix = new PixScenario(output);
        await pix.SeedAsync();
        var attempts = await Task.WhenAll(Enumerable.Range(0, 8)
            .Select(_ => pix.AcceptedAsync("concorrente", 8000)));
        Assert.Single(attempts.Select(p => (p.PaymentId, p.EndToEndId)).Distinct());
        using var conflict = await pix.SubmitAsync("concorrente", 8001);
        Assert.Equal(HttpStatusCode.Conflict, conflict.StatusCode);

        await pix.WaitForStatusAsync(attempts[0].PaymentId, "liquidado");
        await pix.AssertAccountAsync(2000, 0, 8000);
        Assert.Equal(attempts[0].EndToEndId, Assert.Single(await pix.ExternalLedgerAsync()).EndToEndId);
    }

    [Fact]
    public async Task Duas_intencoes_legitimas_de_mesmo_valor_e_destino_geram_dois_pagamentos()
    {
        using var pix = new PixScenario(output);
        await pix.SeedAsync(20000);
        var one = await pix.AcceptedAsync("intencao-1", 8000);
        var two = await pix.AcceptedAsync("intencao-2", 8000);
        Assert.NotEqual(one.PaymentId, two.PaymentId);
        Assert.NotEqual(one.EndToEndId, two.EndToEndId);
        await Task.WhenAll(pix.WaitForStatusAsync(one.PaymentId, "liquidado"),
            pix.WaitForStatusAsync(two.PaymentId, "liquidado"));

        await pix.AssertAccountAsync(4000, 0, 16000);
        var ledger = await pix.ExternalLedgerAsync();
        Assert.Equal(new[] { one.EndToEndId, two.EndToEndId }.Order(), ledger.Select(x => x.EndToEndId).Order());
        Assert.All(ledger, item => Assert.Equal(8000L, item.ValorCentavos));
    }

    [Fact]
    public async Task Rejeicao_definitiva_libera_a_reserva_sem_debito_ou_liquidacao_externa()
    {
        using var pix = new PixScenario(output);
        await pix.SeedAsync();
        await pix.RuleAsync("rejeitar", blockQueries: false);
        var payment = await pix.AcceptedAsync("rejeicao", 8000);
        await pix.WaitForStatusAsync(payment.PaymentId, "rejeitado");
        await pix.AssertAccountAsync(10000, 0, 0);
        Assert.Empty(await pix.ExternalLedgerAsync());
    }

    [Fact]
    public async Task Worker_reprocessa_a_entrega_apos_commit_sem_duplicar_debito()
    {
        using var pix = new PixScenario(output);
        await pix.SeedAsync();
        // This recipient activates the worker's deterministic post-commit, pre-ACK requeue point.
        var payment = await pix.AcceptedAsync("reentrega", 8000, "lab-redelivery");
        await pix.WaitForRedeliveryAsync(payment.PaymentId);
        await pix.WaitForStatusAsync(payment.PaymentId, "liquidado");
        await pix.AssertAccountAsync(2000, 0, 8000);
        Assert.Equal(payment.EndToEndId, Assert.Single(await pix.ExternalLedgerAsync()).EndToEndId);
    }

    [Fact]
    public async Task Devolucoes_concorrentes_preservam_o_original_e_nao_ultrapassam_o_valor_liquidado()
    {
        using var pix = new PixScenario(output);
        await pix.SeedAsync();
        var original = await pix.AcceptedAsync("original", 8000);
        await pix.WaitForStatusAsync(original.PaymentId, "liquidado");

        using var byPayer = await pix.RefundAsync(original.PaymentId, "pagador", 4000, pix.Payer);
        Assert.Equal(HttpStatusCode.Forbidden, byPayer.StatusCode);
        using var forged = await pix.RefundAsync(original.PaymentId, "forjado", 4000, pix.Payer, pix.Recipient);
        Assert.Equal(HttpStatusCode.Forbidden, forged.StatusCode);
        using var missing = await pix.RefundAsync(original.PaymentId, "sem-token", 4000, authorize: false);
        Assert.Equal(HttpStatusCode.Unauthorized, missing.StatusCode);
        using var invalid = await pix.RefundAsync(original.PaymentId, "token-invalido", 4000, tokenOverride: "invalid.token.signature");
        Assert.Equal(HttpStatusCode.Unauthorized, invalid.StatusCode);
        var amounts = new long[] { 6000, 4000 };
        var replies = await Task.WhenAll(amounts.Select(cents => pix.RefundAsync(original.PaymentId, $"dev-{cents}", cents)));
        try
        {
            Assert.Single(replies, reply => reply.StatusCode == HttpStatusCode.Conflict);
            var index = Array.FindIndex(replies, reply => reply.StatusCode == HttpStatusCode.Accepted);
            Assert.InRange(index, 0, replies.Length - 1);
            var accepted = await PixScenario.ReadAsync<Payment>(replies[index]);
            using var repeated = await pix.RefundAsync(original.PaymentId, $"dev-{amounts[index]}", amounts[index]);
            Assert.Equal(HttpStatusCode.Accepted, repeated.StatusCode);
            Assert.Equal(accepted.PaymentId, (await PixScenario.ReadAsync<Payment>(repeated)).PaymentId);
            using var wrongActor = await pix.RefundAsync(original.PaymentId, $"dev-{amounts[index]}", amounts[index], pix.Payer);
            Assert.Equal(HttpStatusCode.Forbidden, wrongActor.StatusCode);
            await pix.WaitForStatusAsync(accepted.PaymentId, "liquidado");
            await pix.WaitForStatusAsync(original.PaymentId, "liquidado");
            var ledger = await pix.ExternalLedgerAsync();
            Assert.Equal(2, ledger.Length);
            var refund = Assert.Single(ledger, item => item.OriginalEndToEndId == original.EndToEndId);
            Assert.Equal(accepted.EndToEndId, refund.EndToEndId);
            Assert.Equal(amounts[index], refund.ValorCentavos);
            Assert.Equal(pix.Payer, refund.Recebedor);
            await pix.AssertAccountAsync(2000 + amounts[index], 0, 8000);
        }
        finally
        {
            foreach (var reply in replies) reply.Dispose();
        }
    }
}
