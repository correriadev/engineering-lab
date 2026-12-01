using System.Diagnostics;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Pix.Psp;
using RabbitMQ.Client;

namespace Pix.Worker;

internal sealed class SettlementConsumer(PixStore store, BrokerOptions broker, ParticipantClient participant,
    IConfiguration config, ILogger<SettlementConsumer> logger) : BrokerStage(store, broker, logger)
{
    protected override async Task RunChannelAsync(IModel channel, CancellationToken stop)
    {
        while (!stop.IsCancellationRequested)
        {
            var delivery = channel.BasicGet(Broker.Queue, autoAck: false);
            if (delivery is null)
            {
                await Task.Delay(150, stop);
                continue;
            }

            PaymentEvent? envelope = null;
            try { envelope = JsonSerializer.Deserialize<PaymentEvent>(delivery.Body.Span, PaymentEvent.Json); }
            catch (JsonException) { /* Invalid envelopes are retained in the durable dead-letter queue. */ }

            if (envelope is not { IsSupported: true })
            {
                Log.LogWarning("Dead-lettered invalid or unsupported settlement envelope");
                channel.BasicReject(delivery.DeliveryTag, requeue: false);
                continue;
            }

            if (await Store.GetOutboxPaymentIdAsync(envelope.EventId, stop) != envelope.PaymentId)
            {
                Log.LogWarning("Dead-lettered inconsistent event identity {EventId}", envelope.EventId);
                channel.BasicReject(delivery.DeliveryTag, requeue: false);
                continue;
            }
            var payment = await Store.GetPaymentAsync(envelope.PaymentId, stop);
            if (payment is null)
            {
                Log.LogWarning("Dead-lettered event {EventId} referencing a missing payment", envelope.EventId);
                channel.BasicReject(delivery.DeliveryTag, requeue: false);
                continue;
            }

            var parent = SettlementTrace.FromHeaders(delivery.BasicProperties.Headers)
                ?? await Store.GetPaymentTraceAsync(payment.PaymentId, stop);
            using var span = SettlementTrace.Start("pix.consume", ActivityKind.Consumer, parent, Log, delivery.Redelivered);

            // Pending work is already durable and belongs to the budgeted reconciler.
            if (payment.Status == "aceito")
            {
                // An unacknowledged message may have reached the participant before a crash.
                var status = await participant.ResolveAsync(payment, delivery.Redelivered, stop);
                if (!delivery.Redelivered && status == "liquidado" &&
                    payment.Recebedor == config["Worker:PauseAfterParticipantFor"])
                {
                    // Used by the isolated crash experiment. The test kills this process while the
                    // broker delivery is unacknowledged and the PSP has not committed the outcome.
                    Log.LogInformation("PIX_LAB_PAUSE_AFTER_EXTERNAL {EventId} {PaymentId}", envelope.EventId, payment.PaymentId);
                    await Task.Delay(Timeout.InfiniteTimeSpan, stop);
                }
                await Store.ApplyResultAsync(envelope.EventId, payment.PaymentId, status, stop);
            }
            if (!delivery.Redelivered && payment.Recebedor == config["Worker:RedeliverBeforeAckFor"])
            {
                channel.BasicNack(delivery.DeliveryTag, multiple: false, requeue: true);
                Log.LogInformation("PIX_LAB_NACK {EventId}", envelope.EventId);
                continue;
            }
            channel.BasicAck(delivery.DeliveryTag, multiple: false);
            if (delivery.Redelivered) Log.LogInformation("PIX_LAB_REDELIVERY {EventId}", envelope.EventId);
        }
    }
}
