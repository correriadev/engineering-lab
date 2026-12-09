using InstantPayments.Lessons.Operations.Topology;

namespace InstantPayments.Lessons.Operations.Tests;

public class TopologyTests
{

    [Fact, Trait("Pattern", "Microservices API Gateway")]
    public async Task Gateway_preserves_identity_when_routing_an_initiation()
    {
        const string body = """{"payer":"A","receiver":"B","amountCents":8000}""";
        using var request = new HttpRequestMessage(HttpMethod.Post, "https://local.test/instant-payments?lang=en")
        {
            Content = new StringContent(body,System.Text.Encoding.UTF8,"application/json")
        };
        request.Headers.Add("X-Client-Id", "payer");
        request.Headers.Add("Idempotency-Key", "p1"); request.Headers.Add("X-Correlation-Id", "c1");
        using var forwarded = await InstantPaymentGateway.ForwardAsync(request, new("https://upstream.test"));
        Assert.Equal(body,await forwarded.Content!.ReadAsStringAsync());
        Assert.Equal("application/json",forwarded.Content.Headers.ContentType!.MediaType);
        Assert.Equal("payer",forwarded.Headers.GetValues("X-Client-Id").Single());
        Assert.Equal("?lang=en",forwarded.RequestUri!.Query);
        Assert.Equal("/payments", forwarded.RequestUri!.AbsolutePath);
        Assert.Equal("p1", forwarded.Headers.GetValues("Idempotency-Key").Single());
        Assert.Equal("c1", forwarded.Headers.GetValues("X-Correlation-Id").Single());
        using var regenerated = new HttpRequestMessage(HttpMethod.Post, forwarded.RequestUri);
        regenerated.Headers.Add("Idempotency-Key", Guid.NewGuid().ToString());
        Assert.NotEqual("p1", regenerated.Headers.GetValues("Idempotency-Key").Single());
    }
}
