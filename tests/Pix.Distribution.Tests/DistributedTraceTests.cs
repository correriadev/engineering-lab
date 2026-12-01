using System.Diagnostics;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Pix.Domain;
using Pix.Participant;
using Pix.Worker;

namespace Pix.Distribution.Tests;

public sealed class DistributedTraceTests
{
    [Fact]
    public async Task Publication_redelivery_and_reconciliation_reach_real_Kestrel_with_the_acceptance_trace()
    {
        var directory = Directory.CreateTempSubdirectory("pix-trace-");
        try
        {
            var store = new ParticipantStore(Path.Combine(directory.FullName, "participant.db"));
            store.Initialize();
            store.SetRule("B", new ReceiverRule("perder_resposta"));

            var builder = WebApplication.CreateBuilder();
            builder.WebHost.ConfigureKestrel(options => options.Listen(IPAddress.Loopback, 0));
            await using var app = builder.Build();
            app.MapSettlements(store);
            await app.StartAsync();
            try
            {
                var address = app.Services.GetRequiredService<IServer>()
                    .Features.Get<IServerAddressesFeature>()!.Addresses.Single();
                using var http = new HttpClient { BaseAddress = new Uri(address) };
                var client = new ParticipantClient(http, NullLogger<ParticipantClient>.Instance);
                var payment = new Payment(Guid.NewGuid(), "E1", "A", "B", 8000, "aceito");
                var traceId = ActivityTraceId.CreateRandom().ToHexString();
                var psp = $"00-{traceId}-{ActivitySpanId.CreateRandom()}-01";
                IDictionary<string, object> headers;
                ActivitySpanId producerId;
                using (var producer = SettlementTrace.Start("pix.publish", ActivityKind.Producer, psp, NullLogger.Instance))
                {
                    headers = SettlementTrace.Headers(producer);
                    producerId = producer.SpanId;
                    Assert.Single(headers);
                }
                var parent = SettlementTrace.FromHeaders(headers);
                using (var delivery = SettlementTrace.Start("pix.consume", ActivityKind.Consumer, parent, NullLogger.Instance))
                {
                    Assert.Equal(producerId, delivery.ParentSpanId);
                    Assert.Equal("em_conciliacao", await client.ResolveAsync(payment, false, default));
                }
                using (var retry = SettlementTrace.Start("pix.consume", ActivityKind.Consumer, parent, NullLogger.Instance, true))
                {
                    Assert.Equal(producerId, retry.ParentSpanId);
                    Assert.Equal("liquidado", await client.ResolveAsync(payment, true, default));
                }
                using (var probe = SettlementTrace.Start("pix.reconcile", ActivityKind.Internal, psp, NullLogger.Instance))
                    Assert.Equal("liquidado", await client.ResolveAsync(payment, true, default));

                var wire = await http.GetFromJsonAsync<TraceObservation[]>($"/lab/traces/{traceId}");
                Assert.NotNull(wire);
                Assert.Equal(new[] { "PUT", "GET", "GET" }, wire.Select(entry => entry.Method));
                Assert.All(wire, entry => Assert.Equal(traceId, entry.TraceId));
                Assert.Equal(3, wire.Select(entry => entry.SpanId).Distinct().Count());
                Assert.Equal(3, wire.Select(entry => entry.ParentSpanId).Distinct().Count());
                Assert.Single(store.Statement());
            }
            finally
            {
                await app.StopAsync();
            }
        }
        finally
        {
            using var cleanup = new Microsoft.Data.Sqlite.SqliteConnection(
                new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder
                {
                    DataSource = Path.Combine(directory.FullName, "participant.db")
                }.ToString());
            Microsoft.Data.Sqlite.SqliteConnection.ClearPool(cleanup);
            directory.Delete(recursive: true);
        }
    }

    [Fact]
    public void Missing_or_malformed_legacy_header_never_prevents_consumption()
    {
        Assert.Null(SettlementTrace.FromHeaders(null));
        Assert.Null(SettlementTrace.FromHeaders(new Dictionary<string,object>
        {
            ["traceparent"] = Encoding.ASCII.GetBytes(new string('x',55))
        }));
        using var span = SettlementTrace.Start("pix.consume", ActivityKind.Consumer, null, NullLogger.Instance);
        Assert.NotEqual(default, span.TraceId);
        Assert.NotNull(SettlementTrace.FromHeaders(SettlementTrace.Headers(span)));
    }
}
