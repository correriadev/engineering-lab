using System.Data;
using System.Diagnostics;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Microsoft.Playwright;
using StackExchange.Redis;
using Xunit;
using Xunit.Abstractions;

namespace Pix.Sample.Tests;

public sealed class SampleJourneys(ITestOutputHelper evidence)
{
    private static string Setting(string key, string? fallback = null) =>
        Environment.GetEnvironmentVariable(key) ?? fallback ?? throw new InvalidOperationException($"Configure {key}.");
    private static string Psp => Setting("PIX_PSP_URL", "http://localhost:5100");
    private static string Participant => Setting("PIX_PARTICIPANT_URL", "http://localhost:5101");
    private readonly string payer = "ui-" + Guid.NewGuid().ToString("N");
    private readonly Guid correlation = Guid.NewGuid();
    private readonly string command = Guid.NewGuid().ToString("N");

    [Fact]
    public async Task Chave_resolvida_uma_vez_e_comprovante_tem_o_mesmo_valor_no_SQL_e_no_Redis()
    {
        await SeedAsync();
        using var http = new HttpClient { BaseAddress = new Uri(Psp) };
        var id = await PayByKey(http);
        Assert.Equal(id, await PayByKey(http));
        Assert.Equal(1, await DirectoryReads());
        await WaitSettled(http, id);
        await using var redis = await ConnectionMultiplexer.ConnectAsync(Setting("PIX_REDIS", "localhost:6379"));
        var cache = redis.GetDatabase();
        var cacheKey = $"pix:comprovantes:{id:D}";
        Assert.False(await cache.KeyExistsAsync(cacheKey));
        var receipt = await http.GetFromJsonAsync<JsonElement>($"/pix/pagamentos/{id}/comprovante");
        var cached = await cache.StringGetAsync(cacheKey);
        var ttl = await cache.KeyTimeToLiveAsync(cacheKey);
        Assert.True(cached.HasValue);
        Assert.True(ttl > TimeSpan.Zero && ttl <= TimeSpan.FromMinutes(5), $"TTL={ttl}");
        using var value = JsonDocument.Parse(cached.ToString());
        Assert.Equal(id, value.RootElement.GetProperty("paymentId").GetGuid());
        Assert.Equal(80L, receipt.GetProperty("valorCentavos").GetInt64());
        Assert.Equal(receipt.GetProperty("endToEndId").GetString(), value.RootElement.GetProperty("endToEndId").GetString());
        Assert.Equal(80L, value.RootElement.GetProperty("valorCentavos").GetInt64());
        await using var connection = new SqlConnection(Setting("PIX_SQL_CONNECTION"));
        await connection.OpenAsync();
        const string query = "SELECT AmountCents FROM dbo.Ledger WHERE PaymentId=@id AND Kind='debito'";
        using var sql = new SqlCommand(query, connection);
        sql.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = id;
        await using var reader = await sql.ExecuteReaderAsync();
        Assert.True(await reader.ReadAsync());
        Assert.Equal(80L, reader.GetInt64(0));
        Assert.False(await reader.ReadAsync());
        evidence.WriteLine($"paymentId={id:D}; SQL=80; Redis=80; TTL={ttl}; consultasDiretorio=1");
        evidence.WriteLine($"DECLARE @id uniqueidentifier='{id:D}'; {query};");
    }

    [Fact]
    public async Task Diretorio_indisponivel_deixa_disponivel_intacto_sem_pagamento_ou_reserva()
    {
        await SeedAsync();
        using var http = new HttpClient { BaseAddress = new Uri(Psp) };
        using var response = await PostKey(http, "lab-indisponivel");
        Assert.Equal(HttpStatusCode.BadGateway, response.StatusCode);
        var error = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("diretorio_indisponivel", error.GetProperty("code").GetString());
        Assert.Equal(1, await DirectoryReads());
        await using var connection = new SqlConnection(Setting("PIX_SQL_CONNECTION"));
        await connection.OpenAsync();
        using var sql = new SqlCommand("""
            SELECT AvailableCents,ReservedCents,(SELECT COUNT(*) FROM dbo.Payments WHERE Pagador=@payer)
            FROM dbo.Accounts WHERE AccountId=@payer
            """, connection);
        sql.Parameters.Add("@payer", SqlDbType.NVarChar, 100).Value = payer;
        await using var reader = await sql.ExecuteReaderAsync();
        Assert.True(await reader.ReadAsync());
        Assert.Equal(10000L, reader.GetInt64(0));
        Assert.Equal(0L, reader.GetInt64(1));
        Assert.Equal(0, reader.GetInt32(2));
        evidence.WriteLine($"correlation={correlation:D}; HTTP=502; disponivel=10000; reservado=0; pagamentos=0");
    }

    [Fact]
    public async Task Pagador_inicia_pix_no_navegador_e_abre_o_comprovante_liquidado()
    {
        await SeedAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var page = await browser.NewPageAsync();
        try
        {
            await page.GotoAsync(Psp);
            await page.GetByLabel("Conta de origem").FillAsync(payer);
            await page.GetByLabel("Valor em reais").FillAsync("80,00");
            await page.GetByRole(AriaRole.Button, new() { Name = "Enviar Pix" }).ClickAsync();
            await page.GetByText("Pagamento aceito.", new() { Exact = false }).WaitForAsync();
            var id = Guid.Parse(await page.GetByLabel("Identificador do pagamento").InputValueAsync());
            using var client = new HttpClient { BaseAddress = new Uri(Psp) };
            await WaitSettled(client, id);
            await page.GetByRole(AriaRole.Button, new() { Name = "Consultar" }).ClickAsync();
            await page.GetByText("Valor liquidado").WaitForAsync();
            Assert.Equal("R$ 80,00", (await page.Locator("#total").InnerTextAsync()).Replace('\u00a0',' '));
            Assert.Equal("Liquidado", await page.Locator("#state").InnerTextAsync());
            evidence.WriteLine($"paymentId={id:D}; portal=Liquidado; comprovante=8000 centavos");
        }
        catch
        {
            try
            {
                await AttachPortalCaptureAsync(page);
            }
            catch (Exception captureError)
            {
                evidence.WriteLine($"Falha ao registrar captura: {captureError.GetType().Name}");
            }
            throw;
        }
        await AttachPortalCaptureAsync(page);
    }

    [Fact]
    public async Task Intencao_sem_resposta_sobrevive_a_outra_tentativa_no_navegador()
    {
        await SeedAsync(20000);
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var page = await browser.NewPageAsync();
        var observed = new List<string>();
        string? firstPayment = null;
        var firstLost = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var secondLost = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        await page.RouteAsync("**/pix/pagamentos", async route =>
        {
            var headers = await route.Request.AllHeadersAsync();
            observed.Add(headers["idempotency-key"]);
            if (observed.Count == 1)
            {
                var response = await route.FetchAsync();
                using var body = JsonDocument.Parse(await response.TextAsync());
                firstPayment = body.RootElement.GetProperty("paymentId").GetString();
                await route.AbortAsync();
                firstLost.TrySetResult();
            }
            else if (observed.Count == 2)
            {
                await route.AbortAsync();
                secondLost.TrySetResult();
            }
            else await route.ContinueAsync();
        });
        await page.GotoAsync(Psp);
        await page.GetByLabel("Conta de origem").FillAsync(payer);
        await page.GetByLabel("Valor em reais").FillAsync("80,00");
        await page.GetByRole(AriaRole.Button, new() { Name = "Enviar Pix" }).ClickAsync();
        await firstLost.Task.WaitAsync(TimeSpan.FromSeconds(15));
        await page.WaitForFunctionAsync("!document.querySelector('#transfer button').disabled");
        await page.GetByLabel("Valor em reais").FillAsync("90,00");
        await page.GetByRole(AriaRole.Button, new() { Name = "Enviar Pix" }).ClickAsync();
        await secondLost.Task.WaitAsync(TimeSpan.FromSeconds(15));
        await page.WaitForFunctionAsync("!document.querySelector('#transfer button').disabled");
        await page.GetByLabel("Valor em reais").FillAsync("80,00");
        await page.GetByRole(AriaRole.Button, new() { Name = "Enviar Pix" }).ClickAsync();
        await page.GetByText("Pagamento aceito.", new() { Exact = false }).WaitForAsync();
        Assert.Equal(observed[0], observed[2]);
        Assert.NotEqual(observed[0], observed[1]);
        Assert.Equal(firstPayment, await page.GetByLabel("Identificador do pagamento").InputValueAsync());
        var id = Guid.Parse(firstPayment!);
        using var client = new HttpClient { BaseAddress = new Uri(Psp) };
        await WaitSettled(client, id);
        await using var connection = new SqlConnection(Setting("PIX_SQL_CONNECTION"));
        await connection.OpenAsync();
        using var command = new SqlCommand("SELECT COUNT(*) FROM dbo.Payments WHERE Pagador=@payer", connection);
        command.Parameters.Add("@payer", SqlDbType.NVarChar, 100).Value = payer;
        Assert.Equal(1, (int)(await command.ExecuteScalarAsync())!);
        var account = await client.GetFromJsonAsync<JsonElement>($"/contas/{payer}");
        Assert.Equal(12000, account.GetProperty("disponivelCentavos").GetInt64());
        Assert.Equal(8000, account.GetProperty("debitadoCentavos").GetInt64());
    }

    private async Task AttachPortalCaptureAsync(IPage page)
    {
        var directory = Environment.GetEnvironmentVariable("PIX_BROWSER_EVIDENCE");
        if (string.IsNullOrWhiteSpace(directory)) return;
        Directory.CreateDirectory(directory);
        var file = $"receipt-{correlation:N}.png";
        await page.ScreenshotAsync(new() { Path = Path.Combine(directory, file), FullPage = true, Timeout = 5000 });
        evidence.WriteLine($"PIX_BROWSER_CAPTURE={file}");
    }

    private async Task SeedAsync(long availableCents = 10000)
    {
        await using var connection = new SqlConnection(Setting("PIX_SQL_CONNECTION"));
        await connection.OpenAsync();
        using var sql = new SqlCommand("INSERT dbo.Accounts(AccountId, AvailableCents) VALUES (@id,@available)", connection);
        sql.Parameters.Add("@id", SqlDbType.NVarChar, 100).Value = payer;
        sql.Parameters.Add("@available", SqlDbType.BigInt).Value = availableCents;
        await sql.ExecuteNonQueryAsync();
    }

    private async Task<HttpResponseMessage> PostKey(HttpClient http, string key)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "/pix/por-chave");
        request.Headers.Add("X-Client-Id", payer);
        request.Headers.Add("Idempotency-Key", command);
        request.Headers.Add("X-Correlation-Id", correlation.ToString("D"));
        request.Content = JsonContent.Create(new { pagador = payer, chave = key, valorCentavos = 80L });
        return await http.SendAsync(request);
    }

    private async Task<Guid> PayByKey(HttpClient http)
    {
        using var response = await PostKey(http, "lab-chave-b");
        Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("paymentId").GetGuid();
    }

    private async Task<int> DirectoryReads()
    {
        using var http = new HttpClient { BaseAddress = new Uri(Participant) };
        return (await http.GetFromJsonAsync<JsonElement>($"/lab/diretorio/consultas/{correlation:D}"))
            .GetProperty("consultas").GetInt32();
    }

    private static async Task WaitSettled(HttpClient http, Guid id)
    {
        var watch = Stopwatch.StartNew();
        string? last = null;
        while (watch.Elapsed < TimeSpan.FromSeconds(45))
        {
            var value = await http.GetFromJsonAsync<JsonElement>($"/pix/pagamentos/{id}");
            last = value.GetProperty("status").GetString();
            if (last == "liquidado") return;
            await Task.Delay(200);
        }
        Assert.Fail($"Pix {id:D} não liquidado no prazo. Último estado: {last}.");
    }
}
