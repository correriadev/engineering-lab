using System.Diagnostics;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Pix.Psp;
using RabbitMQ.Client;

namespace Pix.Worker;

internal static class DeadLetterRedrive
{
    public static async Task<int> RunAsync(Guid eventId, PixStore store, BrokerOptions broker, ILogger logger)
    {
        var paymentId = await store.GetOutboxPaymentIdAsync(eventId, CancellationToken.None);
        if (paymentId is null)
        {
            logger.LogError("No matching outbox event {EventId}; the dead letter was retained", eventId);
            return 2;
        }

        using var connection = broker.Connect("pix-redrive");
        using var channel = connection.CreateModel();
        broker.Declare(channel);
        channel.ConfirmSelect();
        int returned = 0;
        channel.BasicReturn += (_, _) => Interlocked.Exchange(ref returned, 1);
        var count = channel.MessageCount(broker.DeadLetters);
        for (uint i = 0; i < count; i++)
        {
            var entry = channel.BasicGet(broker.DeadLetters, autoAck: false);
            if (entry is null) break;
            // Other dead letters stay unacknowledged and return when the channel closes.
            if (!Guid.TryParse(entry.BasicProperties.MessageId, out var candidate) || candidate != eventId) continue;

            var parent = await store.GetPaymentTraceAsync(paymentId.Value, CancellationToken.None)
                ?? SettlementTrace.FromHeaders(entry.BasicProperties.Headers);
            using var span = SettlementTrace.Start("pix.redrive", ActivityKind.Producer, parent, logger);
            var repaired = new PaymentEvent(1, eventId, paymentId.Value);
            var props = channel.CreateBasicProperties();
            props.Persistent = true;
            props.Headers = SettlementTrace.Headers(span);
            props.ContentType = "application/json";
            props.MessageId = eventId.ToString();
            channel.BasicPublish("", broker.Queue, mandatory: true, props,
                JsonSerializer.SerializeToUtf8Bytes(repaired, PaymentEvent.Json));
            channel.WaitForConfirmsOrDie(TimeSpan.FromSeconds(5));
            if (Volatile.Read(ref returned) != 0)
                throw new IOException("RabbitMQ returned the repaired envelope; the dead letter was retained.");
            channel.BasicAck(entry.DeliveryTag, multiple: false);
            logger.LogInformation("PIX_LAB_REDRIVE {EventId} {PaymentId}", eventId, paymentId);
            return 0;
        }
        logger.LogError("Dead-letter event {EventId} was not found", eventId);
        return 3;
    }
}
