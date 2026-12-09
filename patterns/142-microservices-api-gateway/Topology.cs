namespace InstantPayments.Lessons.Operations.Topology;
public static class InstantPaymentGateway
{
    public static async Task<HttpRequestMessage> ForwardAsync(HttpRequestMessage incoming, Uri upstream, CancellationToken token = default)
    {
        var route = incoming.RequestUri!.AbsolutePath switch {
            "/instant-payments" => "/payments", "/receipt" => "/receipts",
            _ => throw new KeyNotFoundException()
        };
        var target = new Uri(upstream, route + incoming.RequestUri.Query);
        var request = new HttpRequestMessage(incoming.Method, target);
        if (incoming.Content != null)
        {
            // This component exercise forwards bounded JSON payment commands.
            request.Content = new ByteArrayContent(await incoming.Content.ReadAsByteArrayAsync(token));
            foreach (var header in incoming.Content.Headers)
                request.Content.Headers.TryAddWithoutValidation(header.Key, header.Value);
        }
        foreach (var name in new[] { "Idempotency-Key", "X-Client-Id", "X-Correlation-Id" })
            if (incoming.Headers.TryGetValues(name, out var values)) request.Headers.Add(name, values);
        return request;
    }
}
