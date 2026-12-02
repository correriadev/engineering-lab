using System.Diagnostics;
using System.Net;
using System.Net.Http.Json;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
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
        await using var sql = new SqlConnection(SqlConnectionString);
        await sql.OpenAsync();
        await using var seed = new SqlCommand("INSERT dbo.Accounts(AccountId, AvailableCents) VALUES (@payer, @cents)", sql);
        seed.Parameters.AddWithValue("@payer", Payer);
        seed.Parameters.AddWithValue("@cents", availableCents);
        await seed.ExecuteNonQueryAsync();
        output.WriteLine($"Scenario={scenario} initial={availableCents} BRL cents");
    }

    private static string SqlConnectionString => Environment.GetEnvironmentVariable("PIX_SQL_CONNECTION")
        ?? throw new InvalidOperationException("Set PIX_SQL_CONNECTION to the disposable Pix test database.");

    public async Task WaitForRedeliveryAsync(Guid paymentId)
    {
        await using var sql = new SqlConnection(SqlConnectionString);
        await sql.OpenAsync();
        await using var cmd = new SqlCommand("SELECT EventId FROM dbo.Outbox WHERE PaymentId=@id", sql);
        cmd.Parameters.AddWithValue("@id", paymentId);
        var eventId = Assert.IsType<Guid>(await cmd.ExecuteScalarAsync());
        string? suppliedLog = Environment.GetEnvironmentVariable("PIX_WORKER_LOG_FILE");
        string? composeFile = null;
        if (string.IsNullOrEmpty(suppliedLog))
        {
            var root = new DirectoryInfo(AppContext.BaseDirectory);
            while (root is not null && !File.Exists(Path.Combine(root.FullName, "docker-compose.yml")))
                root = root.Parent;
            composeFile = root is null ? throw new DirectoryNotFoundException("Set PIX_WORKER_LOG_FILE for a remote stack.")
                : Path.Combine(root.FullName, "docker-compose.yml");
        }
        await UntilAsync(async () =>
        {
            var logs = string.IsNullOrEmpty(suppliedLog) ? await ComposeWorkerLogsAsync(composeFile!)
                : await File.ReadAllTextAsync(suppliedLog);
            return logs.Contains($"PIX_LAB_NACK {eventId:D}", StringComparison.OrdinalIgnoreCase)
                && logs.Contains($"PIX_LAB_REDELIVERY {eventId:D}", StringComparison.OrdinalIgnoreCase);
        }, observed => observed, $"post-commit NACK and redelivered ACK of event {eventId:D}");
        cmd.CommandText = "SELECT COUNT(*) FROM dbo.Ledger WHERE PaymentId=@id AND Kind='debito'";
        Assert.Equal(1, Assert.IsType<int>(await cmd.ExecuteScalarAsync()));
        output.WriteLine($"Broker redelivered event {eventId:D} after committed debit of {paymentId:D}.");
    }

    private static async Task<string> ComposeWorkerLogsAsync(string composeFile)
    {
        var start = new ProcessStartInfo("docker")
        {
            RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false
        };
        foreach (var arg in new[] { "compose", "-f", composeFile, "logs", "--no-color", "--since", "2m", "worker" })
            start.ArgumentList.Add(arg);
        using var process = Process.Start(start) ?? throw new InvalidOperationException("Could not read worker logs.");
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        var stdout = process.StandardOutput.ReadToEndAsync(timeout.Token);
        var stderr = process.StandardError.ReadToEndAsync(timeout.Token);
        try
        {
            await process.WaitForExitAsync(timeout.Token);
            if (process.ExitCode != 0) throw new InvalidOperationException(await stderr);
            return await stdout;
        }
        finally
        {
            if (!process.HasExited) process.Kill(entireProcessTree: true);
        }
    }

    public async Task RuleAsync(string mode, bool blockQueries)
    {
        using var reply = await participant.PutAsJsonAsync($"/lab/regras/{Recipient}",
            new { modo = mode, consultasBloqueadas = blockQueries });
        reply.EnsureSuccessStatusCode();
    }

    public Task<HttpResponseMessage> SubmitAsync(string key, long cents, string? recipient = null, string? traceParent = null) =>
        SendAsync("/pix/pagamentos", key, new { pagador = Payer, recebedor = recipient ?? Recipient, valorCentavos = cents }, traceParent: traceParent);

    public Task<HttpResponseMessage> RefundAsync(Guid original, string key, long cents, string? initiatingReceiver = null,
        string? claimedReceiver = null, bool authorize = true, string? tokenOverride = null) =>
        SendAsync($"/pix/pagamentos/{original}/devolucoes", key, new { valorCentavos = cents },
            receiverAccount: initiatingReceiver ?? Recipient, claimedReceiver: claimedReceiver, authorize: authorize,
            tokenOverride: tokenOverride);

    private async Task<HttpResponseMessage> SendAsync(string route, string key, object payload, string? receiverAccount = null,
        string? traceParent = null, string? claimedReceiver = null, bool authorize = true, string? tokenOverride = null)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, route);
        request.Headers.Add("X-Client-Id", receiverAccount is null ? ClientId : $"receiver-{scenario}");
        if (receiverAccount is not null && authorize)
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokenOverride ?? RefundToken(receiverAccount));
        if (claimedReceiver is not null) request.Headers.Add("X-Receiver-Account", claimedReceiver);
        request.Headers.Add("Idempotency-Key", key);
        if (traceParent is not null) request.Headers.Add("traceparent", traceParent);
        request.Content = JsonContent.Create(payload);
        return await psp.SendAsync(request);
    }

    private static string RefundToken(string subject)
    {
        var secret = Environment.GetEnvironmentVariable("PIX_AUTH_SECRET")
            ?? throw new InvalidOperationException("Set PIX_AUTH_SECRET to the laboratory signing key.");
        static string Encode(byte[] bytes) => Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
        var header = Encode(JsonSerializer.SerializeToUtf8Bytes(new { alg = "HS256", typ = "JWT" }));
        var payload = Encode(JsonSerializer.SerializeToUtf8Bytes(new
        {
            iss = "engineering-lab", aud = "pix-refund", sub = subject,
            exp = DateTimeOffset.UtcNow.AddMinutes(5).ToUnixTimeSeconds()
        }));
        var input = $"{header}.{payload}";
        var signature = HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), Encoding.ASCII.GetBytes(input));
        return $"{input}.{Encode(signature)}";
    }

    public async Task<Payment> AcceptedAsync(string key, long cents, string? recipient = null, string? traceParent = null)
    {
        using var reply = await SubmitAsync(key, cents, recipient, traceParent);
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

    public sealed record ParticipantSpan(string Method, string TraceId, string SpanId, string ParentSpanId);

    public async Task AssertParticipantTraceAsync(string traceId)
    {
        using var reply = await participant.GetAsync($"/lab/traces/{traceId}");
        var entries = await ReadAsync<ParticipantSpan[]>(reply);
        Assert.Single(entries, entry => entry.Method == "PUT");
        Assert.Contains(entries, entry => entry.Method == "GET");
        Assert.Equal(entries.Length, entries.Select(e => e.SpanId).Distinct().Count());
        Assert.All(entries, entry =>
        {
            Assert.Equal(traceId, entry.TraceId);
            Assert.NotEqual("0000000000000000", entry.ParentSpanId);
            output.WriteLine($"participant {entry.Method} trace={traceId} span={entry.SpanId} parent={entry.ParentSpanId}");
        });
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
