using System.Diagnostics;
using Microsoft.Extensions.Logging.Abstractions;
using Pix.Domain;
using Pix.Worker;
using RabbitMQ.Client;
using Xunit;

namespace Pix.Integration.Tests;

[Trait("Layer", "Integration")]
public sealed class OutboxTraceTests(IsolatedPixDatabase db) : IClassFixture<IsolatedPixDatabase>
{
    [Fact]
    public async Task Repeticao_preserva_trace_da_outbox_e_reentrega_preserva_header_do_publicador()
    {
        using var limit = new CancellationTokenSource(TimeSpan.FromSeconds(45));
        var stop = limit.Token;
        var payer = await db.SeedAsync();
        var request = new PaymentRequest(payer, "B", 8000);
        var traceId = ActivityTraceId.CreateRandom();
        Guid paymentId;
        string firstContext;
        using (var initiation = NewRequest(traceId))
        {
            paymentId = (await db.Store.CreatePaymentAsync(payer, "intent", request, stop)).PaymentId;
            firstContext = initiation.Id!;
        }
        using (NewRequest(ActivityTraceId.CreateRandom()))
            Assert.Equal(paymentId, (await db.Store.CreatePaymentAsync(payer, "intent", request, stop)).PaymentId);
        Assert.Equal(firstContext, await db.Store.GetPaymentTraceAsync(paymentId, stop));

        var broker = new BrokerOptions(Environment.GetEnvironmentVariable("PIX_BROKER_HOST") ?? "127.0.0.1", "pix",
            Environment.GetEnvironmentVariable("PIX_BROKER_PASSWORD") ?? throw new InvalidOperationException("PIX_BROKER_PASSWORD required"),
            "pix.trace." + Guid.NewGuid().ToString("N"));
        using var connection = broker.Connect("trace-observer");
        using var channel = connection.CreateModel();
        broker.Declare(channel);
        using var relay = new OutboxRelay(db.Store, broker, NullLogger<OutboxRelay>.Instance);
        await relay.StartAsync(stop);
        try
        {
            var published = await Receive();
            Assert.False(published.Redelivered);
            var header = SettlementTrace.FromHeaders(published.BasicProperties.Headers);
            Assert.True(ActivityContext.TryParse(header, null, true, out var producer));
            Assert.Equal(traceId, producer.TraceId);
            Assert.NotEqual(firstContext, header);
            channel.BasicNack(published.DeliveryTag, multiple: false, requeue: true);
            var repeated = await Receive();
            Assert.True(repeated.Redelivered);
            Assert.Equal(header, SettlementTrace.FromHeaders(repeated.BasicProperties.Headers));
            channel.BasicAck(repeated.DeliveryTag, multiple: false);
        }
        finally
        {
            await relay.StopAsync(CancellationToken.None);
            channel.QueueDelete(broker.Queue, false, false);
            channel.QueueDelete(broker.DeadLetters, false, false);
        }

        async Task<BasicGetResult> Receive()
        {
            while (true)
            {
                stop.ThrowIfCancellationRequested();
                var delivery = channel.BasicGet(broker.Queue, autoAck: false);
                if (delivery is not null) return delivery;
                await Task.Delay(50, stop);
            }
        }
    }

    private static Activity NewRequest(ActivityTraceId traceId) => new Activity("test.psp")
        .SetIdFormat(ActivityIdFormat.W3C)
        .SetParentId(traceId, ActivitySpanId.CreateRandom(), ActivityTraceFlags.Recorded)
        .Start();
}
