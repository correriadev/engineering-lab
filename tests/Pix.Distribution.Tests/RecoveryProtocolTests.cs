using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.Logging.Abstractions;
using Pix.Domain;
using Pix.Worker;

namespace Pix.Distribution.Tests;

public sealed class RecoveryProtocolTests
{
    private static readonly Payment Pending = new(Guid.NewGuid(), "p1", "a", "b", 8000, "reconciling");

    [Fact]
    public async Task Temporary_query_failure_keeps_the_reservation_without_submitting_again()
    {
        using var handler = new ScriptedHandler(_ => new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));
        using var http = new HttpClient(handler) { BaseAddress = new Uri("http://participant") };
        var client = new ParticipantClient(http, NullLogger<ParticipantClient>.Instance);
        Assert.Equal("reconciling", await client.ResolveAsync(Pending, true, default));
        Assert.Equal(new[] { HttpMethod.Get }, handler.Methods);
    }

    [Fact]
    public async Task Missing_external_record_after_recovery_reuses_the_same_id_for_submission()
    {
        using var handler = new ScriptedHandler(request => request.Method == HttpMethod.Get
            ? new HttpResponseMessage(HttpStatusCode.NotFound) : Receipt(amount: 8000));
        using var http = new HttpClient(handler) { BaseAddress = new Uri("http://participant") };
        var client = new ParticipantClient(http, NullLogger<ParticipantClient>.Instance);
        Assert.Equal("settled", await client.ResolveAsync(Pending, true, default));
        Assert.Equal(new[] { HttpMethod.Get, HttpMethod.Put }, handler.Methods);
        Assert.All(handler.Paths, path => Assert.Equal("/settlements/p1", path));
    }

    [Theory]
    [InlineData(8000, "settled")]
    [InlineData(9000, "reconciling")]
    public async Task Older_participant_fallback_preserves_identity_and_validates_legacy_receipt(long amount, string expected)
    {
        using var handler = new ScriptedHandler(request => request.RequestUri!.AbsolutePath == "/liquidacoes/p1" && request.Method == HttpMethod.Put
            ? new HttpResponseMessage(HttpStatusCode.OK)
              { Content = JsonContent.Create(new { endToEndId = "p1", pagador = "a", recebedor = "b", valorCentavos = amount, status = "liquidado" }) }
            : new HttpResponseMessage(HttpStatusCode.NotFound));
        using var http = new HttpClient(handler) { BaseAddress = new Uri("http://participant") };
        var client = new ParticipantClient(http, NullLogger<ParticipantClient>.Instance);

        Assert.Equal(expected, await client.ResolveAsync(Pending, true, default));
        Assert.Equal(new[] { HttpMethod.Get, HttpMethod.Put, HttpMethod.Get, HttpMethod.Put }, handler.Methods);
        Assert.Equal(new[] { "/settlements/p1", "/settlements/p1", "/liquidacoes/p1", "/liquidacoes/p1" }, handler.Paths);
    }

    [Fact]
    public async Task Unavailable_legacy_query_does_not_submit_again()
    {
        using var handler = new ScriptedHandler(request => request.RequestUri!.AbsolutePath == "/liquidacoes/p1"
            ? new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)
            : new HttpResponseMessage(HttpStatusCode.NotFound));
        using var http = new HttpClient(handler) { BaseAddress = new Uri("http://participant") };
        var client = new ParticipantClient(http, NullLogger<ParticipantClient>.Instance);

        Assert.Equal("reconciling", await client.ResolveAsync(Pending, true, default));
        Assert.Equal(new[] { HttpMethod.Get, HttpMethod.Put, HttpMethod.Get }, handler.Methods);
    }

    [Fact]
    public async Task A_receipt_for_a_different_amount_cannot_confirm_a_payment()
    {
        using var handler = new ScriptedHandler(_ => Receipt(amount: 9000));
        using var http = new HttpClient(handler) { BaseAddress = new Uri("http://participant") };
        var client = new ParticipantClient(http, NullLogger<ParticipantClient>.Instance);
        Assert.Equal("reconciling", await client.ResolveAsync(Pending, false, default));
    }

    private static HttpResponseMessage Receipt(long amount) => new(HttpStatusCode.OK)
    {
        Content = JsonContent.Create(new { endToEndId = "p1", payer = "a", receiver = "b", amountCents = amount, status = "settled" })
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
