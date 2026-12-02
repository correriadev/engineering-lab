using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Pix.Domain;

namespace Pix.Worker;

internal sealed class ParticipantClient(HttpClient http, ILogger<ParticipantClient> logger)
{
    private sealed record Instruction(string Payer, string Receiver, long AmountCents, string? OriginalEndToEndId);
    private sealed record Receipt(string EndToEndId, string Payer, string Receiver, long AmountCents,
        string Status, string? OriginalEndToEndId);

    // The prior wire format remains available during rolling upgrades.
    private sealed record LegacyInstruction(string Pagador, string Recebedor, long ValorCentavos, string? OriginalEndToEndId);
    private sealed record LegacyReceipt(string EndToEndId, string Pagador, string Recebedor, long ValorCentavos,
        string Status, string? OriginalEndToEndId);

    public async Task<string> ResolveAsync(Payment payment, bool consultFirst, CancellationToken stop)
    {
        using var budget = CancellationTokenSource.CreateLinkedTokenSource(stop);
        budget.CancelAfter(TimeSpan.FromSeconds(5));
        var attempt = budget.Token;
        string path = "/settlements/" + Uri.EscapeDataString(payment.EndToEndId);
        try
        {
            if (consultFirst)
            {
                using var lookup = await http.GetAsync(path, attempt);
                if (lookup.StatusCode != HttpStatusCode.NotFound)
                    return await InterpretAsync(lookup, payment, attempt);
            }
            // A 404 can occur if the client crashed before the first submission.
            // The stable external ID makes concurrent resubmission safe at the participant.
            var command = new Instruction(payment.Payer, payment.Receiver, payment.AmountCents, payment.OriginalEndToEndId);
            using var response = await http.PutAsJsonAsync(path, command, attempt);
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                string oldPath = "/liquidacoes/" + Uri.EscapeDataString(payment.EndToEndId);
                if (consultFirst)
                {
                    using var oldLookup = await http.GetAsync(oldPath, attempt);
                    if (oldLookup.StatusCode != HttpStatusCode.NotFound)
                        return await InterpretLegacyAsync(oldLookup, payment, attempt);
                }
                var legacy = new LegacyInstruction(payment.Payer, payment.Receiver, payment.AmountCents, payment.OriginalEndToEndId);
                using var oldResponse = await http.PutAsJsonAsync(oldPath, legacy, attempt);
                return await InterpretLegacyAsync(oldResponse, payment, attempt);
            }
            return await InterpretAsync(response, payment, attempt);
        }
        catch (HttpRequestException e)
        {
            logger.LogWarning(e, "Uncertain participant response for {PaymentId}", payment.PaymentId);
        }
        catch (OperationCanceledException) when (!stop.IsCancellationRequested)
        {
            logger.LogWarning("Participant timeout for {PaymentId}", payment.PaymentId);
        }
        catch (JsonException)
        {
            logger.LogWarning("Invalid response body for {PaymentId}", payment.PaymentId);
        }
        return "reconciling";
    }

    private static async Task<string> InterpretLegacyAsync(HttpResponseMessage response, Payment payment, CancellationToken stop)
    {
        if (!response.IsSuccessStatusCode) return PixRules.Unknown;
        var old = await response.Content.ReadFromJsonAsync<LegacyReceipt>(stop);
        if (old is not null && old.EndToEndId == payment.EndToEndId && old.Pagador == payment.Payer &&
            old.Recebedor == payment.Receiver && old.ValorCentavos == payment.AmountCents &&
            old.OriginalEndToEndId == payment.OriginalEndToEndId && old.Status is "liquidado" or "rejeitado")
            return PixRules.FromStoredStatus(old.Status);
        return PixRules.Unknown;
    }

    private async Task<string> InterpretAsync(HttpResponseMessage response, Payment payment, CancellationToken stop)
    {
        if (!response.IsSuccessStatusCode) return "reconciling";
        var receipt = await response.Content.ReadFromJsonAsync<Receipt>(stop);
        if (receipt is not null && receipt.EndToEndId == payment.EndToEndId && receipt.Payer == payment.Payer &&
            receipt.Receiver == payment.Receiver && receipt.AmountCents == payment.AmountCents &&
            receipt.OriginalEndToEndId == payment.OriginalEndToEndId && receipt.Status is "settled" or "rejected")
            return receipt.Status;
        logger.LogWarning("Unusable participant receipt for {PaymentId}", payment.PaymentId);
        return "reconciling";
    }
}
