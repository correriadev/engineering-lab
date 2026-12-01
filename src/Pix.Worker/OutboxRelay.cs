using System.Text.Json;
using Microsoft.Extensions.Logging;
using Pix.Psp;
using RabbitMQ.Client;

namespace Pix.Worker;

internal sealed class OutboxRelay(PixStore store, BrokerOptions broker, ILogger<OutboxRelay> logger)
    : BrokerStage(store, broker, logger)
{
    protected override async Task RunChannelAsync(IModel channel, CancellationToken stop)
    {
        channel.ConfirmSelect();
        int returned = 0;
        channel.BasicReturn += (_, _) => Interlocked.Exchange(ref returned, 1);
        while (!stop.IsCancellationRequested)
        {
            var rows = await store.GetPendingOutboxAsync(64, stop);
            foreach (var row in rows)
            {
                var message = new PaymentEvent(1, row.EventId, row.PaymentId);
                var properties = channel.CreateBasicProperties();
                properties.Persistent = true;
                properties.ContentType = "application/json";
                properties.MessageId = row.EventId.ToString();
                channel.BasicPublish("", BrokerOptions.Queue, mandatory: true, properties,
                    JsonSerializer.SerializeToUtf8Bytes(message, PaymentEvent.Json));
                channel.WaitForConfirmsOrDie(TimeSpan.FromSeconds(5));
                if (Volatile.Read(ref returned) != 0)
                    throw new IOException("RabbitMQ returned an unroutable outbox event.");
                // A crash before this update intentionally permits a duplicate delivery.
                await store.MarkPublishedAsync(row.EventId, stop);
            }
            if (rows.Count == 0) await Task.Delay(200, stop);
        }
    }
}
