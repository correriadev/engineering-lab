using System.Net;
using InstantPayments.Lessons.Operations.Composition;

namespace InstantPayments.Lessons.Operations.Tests;

public class CompositionTests
{
    private sealed class Handler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("{\"status\":\"settled\",\"newField\":true}") });
    }

    [Fact, Trait("Pattern", "Hexagonal Architecture")]
    public async Task Both_lookup_adapters_pass_the_same_status_contract()
    {
        using var http = new HttpClient(new Handler()) { BaseAddress = new("https://participant.test/") };
        IPartnerStatus[] adapters = [new MemoryPartner(new Dictionary<string,string>{{"p","settled"}}), new HttpPartner(http)];
        foreach (var adapter in adapters) Assert.Equal("settled", await adapter.Get("p"));
        var exactShapeConsumer = "{\"status\":\"settled\"}";
        Assert.NotEqual(exactShapeConsumer, await http.GetStringAsync("settlements/p"));
    }
}
