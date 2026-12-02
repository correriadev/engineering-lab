using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Pix.Psp;

namespace Pix.Worker;

internal sealed class Reconciler(PixStore store, ParticipantClient participant, ILogger<Reconciler> logger)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stop)
    {
        Guid? cursor = null;
        const int pageSize = 32;
        while (!stop.IsCancellationRequested)
        {
            try
            {
                var rows = await store.GetUnresolvedAsync(pageSize, cursor, stop);
                foreach (var payment in rows)
                {
                    cursor = payment.PaymentId;
                    await using var lease = await store.TryAcquireReconciliationLockAsync(payment.PaymentId, stop);
                    if (lease is null) continue;
                    if (!await store.TryClaimReconciliationAsync(payment.PaymentId, stop)) continue;
                    var parent = await store.GetPaymentTraceAsync(payment.PaymentId, stop);
                    using var span = SettlementTrace.Start("pix.reconcile", ActivityKind.Internal, parent, logger);
                    var outcome = await participant.ResolveAsync(payment, consultFirst: true, stop);
                    if (outcome != "em_conciliacao")
                    {
                        // A reconciliation result has its own stable identity, separate from the submitted command.
                        var digest = SHA256.HashData(Encoding.UTF8.GetBytes($"reconciliation/{payment.PaymentId:D}/{outcome}"));
                        var reconciliationId = new Guid(digest.AsSpan(0, 16));
                        await store.ApplyResultAsync(reconciliationId, payment.PaymentId, outcome, stop);
                    }
                }
                if (rows.Count < pageSize)
                {
                    cursor = null;
                    await Task.Delay(500, stop);
                }
            }
            catch (OperationCanceledException) when (stop.IsCancellationRequested) { return; }
            catch (Exception e)
            {
                logger.LogWarning(e, "Reconciliation unavailable; retrying");
                await Task.Delay(TimeSpan.FromSeconds(2), stop);
            }
        }
    }
}
