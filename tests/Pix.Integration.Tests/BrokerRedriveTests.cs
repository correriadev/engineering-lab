using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Pix.Domain;
using Pix.Worker;
using RabbitMQ.Client;
using Xunit;

namespace Pix.Integration.Tests;

[Trait("Layer", "Integration")]
public sealed class BrokerRedriveTests(IsolatedPixDatabase db) : IClassFixture<IsolatedPixDatabase>
{
    [Fact]
    public async Task Evento_vai_a_DLQ_redrive_repara_pela_outbox_e_reentrega_preserva_um_debito()
    {
        var ct = CancellationToken.None;
        var payer = await db.SeedAsync();
        var receiver = $"redrive-{Guid.NewGuid():N}";
        var payment = await db.Store.CreatePaymentAsync(payer, "redrive", new PaymentRequest(payer, receiver, 8000), ct);
        var entry = Assert.Single(await db.Store.GetPendingOutboxAsync(1, ct));
        var broker = new BrokerOptions(Environment.GetEnvironmentVariable("PIX_BROKER_HOST") ?? "127.0.0.1", "pix",
            Environment.GetEnvironmentVariable("PIX_BROKER_PASSWORD") ?? throw new InvalidOperationException("PIX_BROKER_PASSWORD required"),
            "pix.tests." + Guid.NewGuid().ToString("N"));
        using var conn = broker.Connect("test-redrive");
        using var channel = conn.CreateModel();
        broker.Declare(channel);
        channel.ConfirmSelect();

        using var http = new HttpClient { BaseAddress = new Uri(Environment.GetEnvironmentVariable("PIX_PARTICIPANT_URL") ?? "http://localhost:5101") };
        var settings = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
            { ["Worker:RedeliverBeforeAckFor"] = receiver }).Build();
        var trace = new AckLog();
        using var consumer = new SettlementConsumer(db.Store, broker, new ParticipantClient(http,
            NullLogger<ParticipantClient>.Instance), settings, trace);
        await consumer.StartAsync(ct);
        try
        {
            // A supported envelope with a deliberately inconsistent mapping must also be quarantined.
            // The AMQP event ID is genuine. Its authoritative payment is recoverable from this isolated outbox.
            var invalid = new PaymentEvent(1, entry.EventId, Guid.NewGuid());
            var props = channel.CreateBasicProperties();
            props.Persistent = true;
            props.MessageId = entry.EventId.ToString();
            channel.BasicPublish("", broker.Queue, true, props, JsonSerializer.SerializeToUtf8Bytes(invalid, PaymentEvent.Json));
            channel.WaitForConfirmsOrDie(TimeSpan.FromSeconds(5));
            await WaitForAsync(() => channel.MessageCount(broker.DeadLetters) == 1);
            Assert.Equal("aceito", (await db.Store.GetPaymentAsync(payment.PaymentId, ct))!.Status);
            Assert.Equal(8000L, (await db.Store.GetAccountAsync(payer, ct))!.ReservadoCentavos);
            Assert.Equal(System.Net.HttpStatusCode.NotFound, (await http.GetAsync("/liquidacoes/" + payment.EndToEndId)).StatusCode);

            Assert.Equal(2, await DeadLetterRedrive.RunAsync(Guid.NewGuid(), db.Store, broker, NullLogger.Instance));
            Assert.Equal(1u, channel.MessageCount(broker.DeadLetters));
            Assert.Equal(0, await DeadLetterRedrive.RunAsync(entry.EventId, db.Store, broker, NullLogger.Instance));
            await trace.Acknowledged.Task.WaitAsync(TimeSpan.FromSeconds(45));
            Assert.Equal(entry.EventId, await trace.Acknowledged.Task);
            Assert.Equal(0u, channel.MessageCount(broker.DeadLetters));
            Assert.Equal(3, await DeadLetterRedrive.RunAsync(entry.EventId, db.Store, broker, NullLogger.Instance));

            var account = (await db.Store.GetAccountAsync(payer, ct))!;
            Assert.Equal(0, account.ReservadoCentavos);
            Assert.Equal(8000, account.DebitadoCentavos);
            Assert.Equal(2000, account.DisponivelCentavos);
            Assert.Equal(1, await db.CountAsync("SELECT COUNT(*) FROM dbo.Ledger WHERE PaymentId=@id AND Kind='debito'", payment.PaymentId));
            var external = await http.GetFromJsonAsync<JsonElement[]>("/extrato");
            Assert.Single(external!, row => row.GetProperty("endToEndId").GetString() == payment.EndToEndId);
        }
        finally
        {
            await consumer.StopAsync(ct);
            channel.QueueDelete(broker.Queue, false, false);
            channel.QueueDelete(broker.DeadLetters, false, false);
        }
    }

    private static async Task WaitForAsync(Func<bool> condition)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(45));
        while (!condition()) await Task.Delay(100, timeout.Token);
    }

    private sealed class AckLog : ILogger<SettlementConsumer>
    {
        public TaskCompletionSource<Guid> Acknowledged { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel level) => true;
        public void Log<TState>(LogLevel level, EventId id, TState state, Exception? error, Func<TState, Exception?, string> format)
        {
            const string prefix = "PIX_LAB_REDELIVERY ";
            var message = format(state, error);
            if (message.StartsWith(prefix, StringComparison.Ordinal) &&
                Guid.TryParse(message[prefix.Length..], out var eventId)) Acknowledged.TrySetResult(eventId);
        }
    }
}
