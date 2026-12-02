using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.Logging.Abstractions;
using Pix.Domain;
using Pix.Worker;

namespace Pix.Distribution.Tests;

public sealed class RecoveryProtocolTests
{
    private static readonly Payment Pending = new(Guid.NewGuid(), "p1", "a", "b", 8000, "em_conciliacao");

    [Fact]
    public async Task Temporary_query_failure_keeps_the_reservation_without_submitting_again()
    {
        using var handler = new ScriptedHandler(_ => new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));
        using var http = new HttpClient(handler) { BaseAddress = new Uri("http://participant") };
        var client = new ParticipantClient(http, NullLogger<ParticipantClient>.Instance);
        Assert.Equal("em_conciliacao", await client.ResolveAsync(Pending, true, default));
        Assert.Equal(new[] { HttpMethod.Get }, handler.Methods);
    }

    [Fact]
    public async Task Missing_external_record_after_recovery_reuses_the_same_id_for_submission()
    {
        using var handler = new ScriptedHandler(request => request.Method == HttpMethod.Get
            ? new HttpResponseMessage(HttpStatusCode.NotFound) : Receipt(amount: 8000));
        using var http = new HttpClient(handler) { BaseAddress = new Uri("http://participant") };
        var client = new ParticipantClient(http, NullLogger<ParticipantClient>.Instance);
        Assert.Equal("liquidado", await client.ResolveAsync(Pending, true, default));
        Assert.Equal(new[] { HttpMethod.Get, HttpMethod.Put }, handler.Methods);
        Assert.All(handler.Paths, path => Assert.Equal("/liquidacoes/p1", path));
    }

    [Fact]
    public async Task A_receipt_for_a_different_amount_cannot_confirm_a_payment()
    {
        using var handler = new ScriptedHandler(_ => Receipt(amount: 9000));
        using var http = new HttpClient(handler) { BaseAddress = new Uri("http://participant") };
        var client = new ParticipantClient(http, NullLogger<ParticipantClient>.Instance);
        Assert.Equal("em_conciliacao", await client.ResolveAsync(Pending, false, default));
    }

    private static HttpResponseMessage Receipt(long amount) => new(HttpStatusCode.OK)
    {
        Content = JsonContent.Create(new { endToEndId = "p1", pagador = "a", recebedor = "b", valorCentavos = amount, status = "liquidado" })
    };

    private sealed class ScriptedHandler(Func<HttpRequestMessage, HttpResponseMessage> reply) : HttpMessageHandler
    {
        public List<HttpMethod> Methods { get; } = [];
        public List<string> Paths { get; } = [];
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Methods.Add(request.Method);
            Paths.Add(request.RequestUri!.AbsolutePath);
            return Task.FromResult(reply(request));
        }
    }
}
