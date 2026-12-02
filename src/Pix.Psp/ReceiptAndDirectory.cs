using System.Net;
using System.Text.Json;
using Pix.Domain;
using Pix.Psp;
using StackExchange.Redis;

public sealed record KeyTransfer(string Pagador, string Chave, long ValorCentavos);

public sealed record Receipt(Guid PaymentId, string EndToEndId, long ValorCentavos,
    string Pagador, string Recebedor, string Status);

public static class ReceiptAndDirectory
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public static void AddPixReadServices(this IServiceCollection services, IConfiguration config)
    {
        services.AddHttpClient("pix-directory", client =>
        {
            client.BaseAddress = new Uri(config["Directory:BaseUrl"] ?? "http://localhost:5101");
            client.Timeout = TimeSpan.FromSeconds(3);
        });
        services.AddSingleton(_ =>
        {
            var redis = ConfigurationOptions.Parse(config.GetConnectionString("Redis") ?? "localhost:6379");
            redis.AbortOnConnectFail = false;
            redis.ConnectTimeout = 1000;
            redis.AsyncTimeout = 1000;
            return new Lazy<Task<ConnectionMultiplexer>>(() => ConnectionMultiplexer.ConnectAsync(redis));
        });
    }

    public static void MapPixReads(this WebApplication app)
    {
        app.MapPost("/pix/por-chave", InitiateByKey);
        app.MapGet("/pix/pagamentos/{id:guid}/comprovante", ReadReceipt);
    }

    private static async Task<IResult> InitiateByKey(KeyTransfer input, HttpRequest http,
        PixStore store, IHttpClientFactory clients, CancellationToken cancellation)
    {
        string client = RequiredHeader(http, "X-Client-Id");
        string key = RequiredHeader(http, "Idempotency-Key");
        PixRules.RequireIdentifier(client, 100);
        PixRules.RequireIdentifier(key, 128);
        PixRules.RequireIdentifier(input.Pagador, 100);
        PixRules.RequireIdentifier(input.Chave, 100);
        PixRules.RequirePositive(input.ValorCentavos);

        var existing = await store.FindCommandAsync(client, key, cancellation);
        string receiver;
        if (existing is not null)
        {
            receiver = existing.Recebedor;
        }
        else
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, "/diretorio/" + Uri.EscapeDataString(input.Chave));
            if (Guid.TryParse(http.Headers["X-Correlation-Id"].ToString(), out var correlation))
                request.Headers.Add("X-Correlation-Id", correlation.ToString("D"));
            try
            {
                using var response = await clients.CreateClient("pix-directory").SendAsync(request, cancellation);
                if (response.StatusCode == HttpStatusCode.NotFound)
                    return Results.UnprocessableEntity(new { code = "chave_inexistente" });
                if (!response.IsSuccessStatusCode) return Unavailable();
                var resolved = await response.Content.ReadFromJsonAsync<DirectoryEntry>(cancellation);
                if (resolved?.Chave != input.Chave || string.IsNullOrWhiteSpace(resolved.Recebedor))
                    return Unavailable();
                receiver = resolved.Recebedor;
            }
            catch (Exception e) when (e is HttpRequestException or JsonException ||
                                       (e is OperationCanceledException && !cancellation.IsCancellationRequested))
            {
                return Unavailable();
            }
        }
        var payment = await store.CreatePaymentAsync(client, key,
            new PaymentRequest(input.Pagador, receiver, input.ValorCentavos) { PixKey = input.Chave }, cancellation);
        return Results.Accepted($"/pix/pagamentos/{payment.PaymentId}", payment);
    }

    private static string RequiredHeader(HttpRequest request, string name)
    {
        if (!request.Headers.TryGetValue(name, out var values) || values.Count != 1 || string.IsNullOrWhiteSpace(values[0]))
            throw new PixRuleException("cabecalho_invalido");
        return values[0]!;
    }

    private static IResult Unavailable() => Results.Json(new { code = "diretorio_indisponivel" }, statusCode: 502);

    private static async Task<IResult> ReadReceipt(Guid id, PixStore store,
        Lazy<Task<ConnectionMultiplexer>> redis, CancellationToken cancellation)
    {
        var cacheKey = $"pix:comprovantes:{id:D}";
        IDatabase? cache = null;
        try
        {
            cache = (await redis.Value.WaitAsync(cancellation)).GetDatabase();
            var raw = await cache.StringGetAsync(cacheKey);
            if (!raw.IsNull && JsonSerializer.Deserialize<Receipt>((string)raw!, Json) is { } cached &&
                cached.PaymentId == id && cached.Status == PixRules.Settled)
                return Results.Ok(cached);
        }
        catch (Exception e) when (e is RedisException or JsonException or TimeoutException)
        {
            // A receipt can be reconstructed from its immutable settlement.
        }
        var payment = await store.GetPaymentAsync(id, cancellation);
        if (payment is null) return Results.NotFound();
        if (payment.Status != PixRules.Settled)
            return Results.Conflict(new { code = "sem_liquidacao", status = payment.Status });
        var receipt = new Receipt(payment.PaymentId, payment.EndToEndId, payment.ValorCentavos,
            payment.Pagador, payment.Recebedor, payment.Status);
        if (cache is not null)
        {
            try { await cache.StringSetAsync(cacheKey, JsonSerializer.Serialize(receipt, Json), TimeSpan.FromMinutes(5)); }
            catch (Exception e) when (e is RedisException or TimeoutException) { /* SQL remains authoritative. */ }
        }
        return Results.Ok(receipt);
    }

    private sealed record DirectoryEntry(string Chave, string Recebedor);
}
