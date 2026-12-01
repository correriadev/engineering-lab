using System.Text.Json;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Pix.Psp;
using RabbitMQ.Client;

namespace Pix.Worker;

internal sealed record BrokerOptions(string Host, string Username, string Password)
{
    public const string Queue = "pix.liquidacoes";
    public const string DeadLetters = "pix.liquidacoes.dlq";

    public IConnection Connect(string name) => new ConnectionFactory
    {
        HostName = Host, UserName = Username, Password = Password,
        AutomaticRecoveryEnabled = false, RequestedConnectionTimeout = TimeSpan.FromSeconds(5)
    }.CreateConnection(name);

    public static void Declare(IModel channel)
    {
        channel.QueueDeclare(DeadLetters, durable: true, exclusive: false, autoDelete: false, arguments: null);
        channel.QueueDeclare(Queue, durable: true, exclusive: false, autoDelete: false,
            arguments: new Dictionary<string, object>
            {
                ["x-dead-letter-exchange"] = "",
                ["x-dead-letter-routing-key"] = DeadLetters
            });
    }
}

internal sealed record PaymentEvent(int Version, Guid EventId, Guid PaymentId)
{
    public static JsonSerializerOptions Json { get; } = new(JsonSerializerDefaults.Web);
    public bool IsSupported => Version == 1 && EventId != Guid.Empty && PaymentId != Guid.Empty;
}

internal abstract class BrokerStage(PixStore store, BrokerOptions broker, ILogger logger) : BackgroundService
{
    protected abstract Task RunChannelAsync(IModel channel, CancellationToken stop);
    protected override async Task ExecuteAsync(CancellationToken stop)
    {
        while (!stop.IsCancellationRequested)
        {
            try
            {
                await store.InitializeAsync(stop);
                using var connection = broker.Connect(GetType().Name);
                using var channel = connection.CreateModel();
                BrokerOptions.Declare(channel);
                await RunChannelAsync(channel, stop);
            }
            catch (OperationCanceledException) when (stop.IsCancellationRequested) { return; }
            catch (Exception e)
            {
                // Disposing the channel requeues all unacknowledged deliveries.
                logger.LogWarning(e, "{Stage} disconnected; retrying", GetType().Name);
                await Task.Delay(TimeSpan.FromSeconds(2), stop);
            }
        }
    }
}
