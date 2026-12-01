using System.Diagnostics;
using System.Net;
using System.Net.Http.Json;
using Microsoft.Data.SqlClient;
using Xunit;
using Xunit.Abstractions;
using Xunit.Sdk;

namespace Pix.E2E.Tests;

internal sealed record Payment(Guid PaymentId, string EndToEndId, string Status);
internal sealed record Account(long DisponivelCentavos, long ReservadoCentavos, long DebitadoCentavos);
internal sealed record Entry(string EndToEndId, string Pagador, string Recebedor, long ValorCentavos,
    string Status, string? OriginalEndToEndId);

internal sealed class PixScenario : IDisposable
{
    private readonly ITestOutputHelper output;
    private readonly HttpClient psp = Client("PIX_PSP_URL", "http://localhost:5100");
    private readonly HttpClient participant = Client("PIX_PARTICIPANT_URL", "http://localhost:5101");
    private static readonly TimeSpan Deadline = TimeSpan.FromSeconds(60);
    private readonly string scenario = Guid.NewGuid().ToString("N");

    public PixScenario(ITestOutputHelper output) => this.output = output;
    public string Payer => $"qa-{scenario}";
    public string Recipient => $"dest-{scenario}";
    public string ClientId => $"client-{scenario}";

    private static HttpClient Client(string variable, string fallback) => new()
    {
        BaseAddress = new Uri(Environment.GetEnvironmentVariable(variable) ?? fallback),
        Timeout = TimeSpan.FromSeconds(12)
    };

    public async Task SeedAsync(long availableCents = 10000)
    {
        string connectionString = Environment.GetEnvironmentVariable("PIX_SQL_CONNECTION")
            ?? throw new InvalidOperationException("Set PIX_SQL_CONNECTION to the disposable Pix test database.");
        await using var sql = new SqlConnection(connectionString);
        await sql.OpenAsync();
        await using var seed = new SqlCommand("INSERT dbo.Accounts(AccountId, AvailableCents) VALUES (@payer, @cents)", sql);
        seed.Parameters.AddWithValue("@payer", Payer);
        seed.Parameters.AddWithValue("@cents", availableCents);
        await seed.ExecuteNonQueryAsync();
        output.WriteLine($"Scenario={scenario} initial={availableCents} BRL cents");
    }

    public async Task RuleAsync(string mode, bool blockQueries)
    {
        using var reply = await participant.PutAsJsonAsync($"/lab/regras/{Recipient}",
            new { modo = mode, consultasBloqueadas = blockQueries });
        reply.EnsureSuccessStatusCode();
    }

    public Task<HttpResponseMessage> SubmitAsync(string key, long cents, string? recipient = null) =>
        SendAsync("/pix/pagamentos", key, new { pagador = Payer, recebedor = recipient ?? Recipient, valorCentavos = cents });

    public Task<HttpResponseMessage> RefundAsync(Guid original, string key, long cents, string? initiatingReceiver = null) =>
        SendAsync($"/pix/pagamentos/{original}/devolucoes", key, new { valorCentavos = cents },
            receiverAccount: initiatingReceiver ?? Recipient);

    private async Task<HttpResponseMessage> SendAsync(string route, string key, object payload, string? receiverAccount = null)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, route);
        request.Headers.Add("X-Client-Id", receiverAccount is null ? ClientId : $"receiver-{scenario}");
        if (receiverAccount is not null) request.Headers.Add("X-Receiver-Account", receiverAccount);
        request.Headers.Add("Idempotency-Key", key);
        request.Content = JsonContent.Create(payload);
        return await psp.SendAsync(request);
    }

    public async Task<Payment> AcceptedAsync(string key, long cents, string? recipient = null)
    {
        using var reply = await SubmitAsync(key, cents, recipient);
        Assert.Equal(HttpStatusCode.Accepted, reply.StatusCode);
        var payment = await ReadAsync<Payment>(reply);
        Assert.NotEqual(Guid.Empty, payment.PaymentId);
        Assert.False(string.IsNullOrWhiteSpace(payment.EndToEndId));
        output.WriteLine($"POST accepted paymentId={payment.PaymentId} endToEndId={payment.EndToEndId} cents={cents}");
        return payment;
    }

    public async Task<Payment> WaitForStatusAsync(Guid id, string status)
    {
        var payment = await UntilAsync(async () =>
        {
            using var reply = await psp.GetAsync($"/pix/pagamentos/{id}");
            return await ReadAsync<Payment>(reply);
        }, current => current.Status == status, $"PSP {id} to reach {status}");
        Assert.Equal(id, payment.PaymentId);
        output.WriteLine($"PSP {id} status={status}");
        return payment;
    }

    public async Task<Entry[]> ExternalLedgerAsync()
    {
        using var reply = await participant.GetAsync("/extrato");
        var ledger = await ReadAsync<Entry[]>(reply);
        return ledger.Where(e => e.Pagador == Payer || e.Recebedor == Payer).ToArray();
    }

    public async Task AssertAccountAsync(long available, long reserved, long debited)
    {
        using var reply = await psp.GetAsync($"/contas/{Payer}");
        var account = await ReadAsync<Account>(reply);
        output.WriteLine($"PSP available={account.DisponivelCentavos}, reserved={account.ReservadoCentavos}, debited={account.DebitadoCentavos}");
        Assert.Equal(new Account(available, reserved, debited), account);
    }

    public static async Task<T> UntilAsync<T>(Func<Task<T>> read, Func<T, bool> matches, string condition)
    {
        var watch = Stopwatch.StartNew();
        T last;
        do
        {
            last = await read();
            if (matches(last)) return last;
            await Task.Delay(TimeSpan.FromMilliseconds(150));
        } while (watch.Elapsed < Deadline);
        throw new XunitException($"Timed out waiting for {condition}. Last value: {System.Text.Json.JsonSerializer.Serialize(last)}");
    }

    public static async Task<T> ReadAsync<T>(HttpResponseMessage reply)
    {
        reply.EnsureSuccessStatusCode();
        return await reply.Content.ReadFromJsonAsync<T>()
            ?? throw new XunitException("Response contained JSON null.");
    }

    public void Dispose()
    {
        psp.Dispose();
        participant.Dispose();
    }
}
