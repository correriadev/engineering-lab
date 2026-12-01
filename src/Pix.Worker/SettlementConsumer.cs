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
            var delivery = channel.BasicGet(BrokerOptions.Queue, autoAck: false);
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
                logger.LogWarning("Dead-lettered invalid or unsupported settlement envelope");
                channel.BasicReject(delivery.DeliveryTag, requeue: false);
                continue;
            }

            var payment = await store.GetPaymentAsync(envelope.PaymentId, stop);
            if (payment is null)
            {
                logger.LogWarning("Dead-lettered event {EventId} referencing a missing payment", envelope.EventId);
                channel.BasicReject(delivery.DeliveryTag, requeue: false);
                continue;
            }

            if (payment.Status is not ("liquidado" or "rejeitado"))
            {
                // An unacknowledged message may have reached the participant before a crash.
                var consultFirst = delivery.Redelivered || payment.Status == "em_conciliacao";
                var status = await participant.ResolveAsync(payment, consultFirst, stop);
                await store.ApplyResultAsync(envelope.EventId, payment.PaymentId, status, stop);
            }
            if (!delivery.Redelivered && payment.Recebedor == config["Worker:RedeliverBeforeAckFor"])
            {
                channel.BasicNack(delivery.DeliveryTag, multiple: false, requeue: true);
                logger.LogInformation("PIX_LAB_NACK {EventId}", envelope.EventId);
                continue;
            }
            channel.BasicAck(delivery.DeliveryTag, multiple: false);
            if (delivery.Redelivered) logger.LogInformation("PIX_LAB_REDELIVERY {EventId}", envelope.EventId);
        }
    }
}
