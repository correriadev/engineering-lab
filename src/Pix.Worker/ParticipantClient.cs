using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Pix.Domain;

namespace Pix.Worker;

internal sealed class ParticipantClient(HttpClient http, ILogger<ParticipantClient> logger)
{
    private sealed record Instruction(string Pagador, string Recebedor, long ValorCentavos, string? OriginalEndToEndId);
    private sealed record Receipt(string EndToEndId, string Pagador, string Recebedor, long ValorCentavos,
        string Status, string? OriginalEndToEndId);

    public async Task<string> ResolveAsync(Payment payment, bool consultFirst, CancellationToken stop)
    {
        using var budget = CancellationTokenSource.CreateLinkedTokenSource(stop);
        budget.CancelAfter(TimeSpan.FromSeconds(5));
        var attempt = budget.Token;
        string path = "/liquidacoes/" + Uri.EscapeDataString(payment.EndToEndId);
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
            var command = new Instruction(payment.Pagador, payment.Recebedor, payment.ValorCentavos, payment.OriginalEndToEndId);
            using var response = await http.PutAsJsonAsync(path, command, attempt);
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
        return "em_conciliacao";
    }

    private async Task<string> InterpretAsync(HttpResponseMessage response, Payment payment, CancellationToken stop)
    {
        if (!response.IsSuccessStatusCode) return "em_conciliacao";
        var receipt = await response.Content.ReadFromJsonAsync<Receipt>(stop);
        if (receipt is not null && receipt.EndToEndId == payment.EndToEndId && receipt.Pagador == payment.Pagador &&
            receipt.Recebedor == payment.Recebedor && receipt.ValorCentavos == payment.ValorCentavos &&
            receipt.OriginalEndToEndId == payment.OriginalEndToEndId && receipt.Status is "liquidado" or "rejeitado")
            return receipt.Status;
        logger.LogWarning("Unusable participant receipt for {PaymentId}", payment.PaymentId);
        return "em_conciliacao";
    }
}
