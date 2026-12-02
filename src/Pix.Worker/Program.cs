using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Pix.Psp;
using Pix.Worker;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddSingleton(new PixStore(builder.Configuration.GetConnectionString("Pix") ??
    throw new InvalidOperationException("ConnectionStrings:Pix is required")));
builder.Services.AddSingleton(new BrokerOptions(builder.Configuration["RabbitMq:Host"] ?? "localhost",
    builder.Configuration["RabbitMq:Username"] ?? "guest", builder.Configuration["RabbitMq:Password"] ?? "guest"));
builder.Services.AddHttpClient<ParticipantClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Participant:BaseUrl"] ?? "http://localhost:5101");
    client.Timeout = TimeSpan.FromSeconds(5);
});
builder.Services.AddHostedService<OutboxRelay>();
builder.Services.AddHostedService<SettlementConsumer>();
builder.Services.AddHostedService<Reconciler>();
using var host = builder.Build();
if (args is ["--redrive", var rawId])
{
    if (!Guid.TryParse(rawId, out var eventId)) return 2;
    return await DeadLetterRedrive.RunAsync(eventId, host.Services.GetRequiredService<PixStore>(),
        host.Services.GetRequiredService<BrokerOptions>(), host.Services.GetRequiredService<ILoggerFactory>().CreateLogger("Redrive"));
}
await host.RunAsync();
return 0;
