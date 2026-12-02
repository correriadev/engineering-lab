using System.Globalization;
using System.Text.Json;

namespace Pix.Lessons.Operations.Composition;

public readonly record struct PixKey
{
    public string Value { get; }
    public PixKey(string text) => Value = text.Trim().ToLowerInvariant();
}

public sealed class Balance(long available)
{
    public long Available { get; private set; } = available;
    public void Reserve(long cents)
    {
        if (cents <= 0 || cents > Available) throw new InvalidOperationException("saldo");
        Available -= cents;
    }
}

public interface IBalances { Balance For(string account); }
public sealed class Accounts : IBalances
{
    private readonly Dictionary<string,Balance> rows = [];
    public Balance For(string account) => rows[account];
    public void Seed(string account, long amount) => rows.Add(account, new Balance(amount));
}

public interface IPartnerStatus { Task<string> Get(string id); }
public sealed class HttpPartner(HttpClient http) : IPartnerStatus
{
    public async Task<string> Get(string id)
    {
        using var response = await http.GetAsync("liquidacoes/" + Uri.EscapeDataString(id));
        response.EnsureSuccessStatusCode();
        using var payload = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return payload.RootElement.GetProperty("status").GetString() ?? throw new FormatException("status");
    }
}
public sealed class MemoryPartner(IReadOnlyDictionary<string,string> states) : IPartnerStatus
{
    public Task<string> Get(string id) => Task.FromResult(states[id]);
}
public sealed class ReserveFunds(IBalances accounts, Func<long> clock)
{
    public (long Left, long Tick) For(string account, long cents)
    {
        var balance = accounts.For(account); balance.Reserve(cents); return (balance.Available, clock());
    }
}

public sealed class StatementLayer(IBalances accounts)
{
    public long Available(string account) => accounts.For(account).Available;
}
public sealed class ReceiptPage(StatementLayer service)
{
    public string Display(string account) => service.Available(account).ToString(CultureInfo.InvariantCulture);
}

public static class ResourceScope
{
    public static T With<T>(Func<IDisposable> open, Func<T> work)
    {
        using var resource = open(); return work();
    }
    public static async Task Read(Func<IAsyncDisposable> open, Func<CancellationToken,Task> read,
        CancellationToken token)
    {
        await using var resource = open(); await read(token);
    }
}

public interface IRedrivable { Guid EventId { get; } }
public sealed record Confirm(Guid EventId) : IRedrivable;
public sealed class Consumer
{
    private readonly HashSet<Guid> observed = [];
    public int Applied { get; private set; }
    public void Receive(IRedrivable message) { if (observed.Add(message.EventId)) Applied++; }
}

public sealed class ParticipantOptions { public string Address { get; set; } = ""; }
public sealed class SharedOptions
{
    private static string address = "";
    public string Address { get => address; set => address = value; }
}
public sealed class PartnerClients(long lifetime)
{
    public sealed record Client(string Partner);
    private readonly Dictionary<string, (Client Client, long Until)> clients = [];
    public Client Get(string partner, long now)
    {
        foreach (var key in clients.Where(p => p.Value.Until <= now).Select(p => p.Key).ToArray()) clients.Remove(key);
        if (!clients.TryGetValue(partner, out var entry))
            clients.Add(partner, entry = (new(partner), now + lifetime));
        return entry.Client;
    }
    public int Count => clients.Count;
}

public static class OptionalNotice
{
    public static bool Send(Action deliver)
    {
        try { deliver(); return true; }
        catch (IOException) { return false; }
    }
}
public sealed class PaymentFixture
{
    public Balance Account { get; init; } = new(10000);
    public string Status { get; init; } = "aceito";
    public static PaymentFixture Pending() => new() { Status = "em_conciliacao" };
}

public interface IReceiptIdentity { string Identifier { get; } }
public sealed record OutgoingReceipt(string Identifier) : IReceiptIdentity;
public sealed record RefundReceipt(string Identifier) : IReceiptIdentity;
public static class ReceiptPrivacy
{
    public static string Mask(IReceiptIdentity receipt)
    {
        var id = receipt.Identifier;
        return new string('*', Math.Max(0, id.Length - 3)) + id[^Math.Min(3, id.Length)..];
    }
}

public sealed class PaymentService(IBalances balances)
{
    private readonly Dictionary<string,(string Account, long Amount)> intents = [];
    public void Initiate(string id, string account, long amount)
    {
        if (intents.TryGetValue(id, out var original))
        {
            if (original != (account, amount)) throw new InvalidOperationException("conflict");
            return;
        }
        balances.For(account).Reserve(amount);
        intents.Add(id, (account, amount));
    }
}

public sealed class Locator
{
    private readonly Dictionary<Type,object> entries = [];
    public void Register<T>(T value) where T : notnull => entries[typeof(T)] = value;
    public T Resolve<T>() where T : notnull => (T)entries[typeof(T)];
}
public sealed class StatusCatalog
{
    public static StatusCatalog Instance { get; } = new();
    private StatusCatalog() { }
    public string Decode(int status) => status switch { 0 => "liquidado", 1 => "rejeitado", _ => "desconhecido" };
}

public abstract class PartnerBehavior
{
    private readonly List<string> responses = [];
    public IReadOnlyList<string> Responses => responses.AsReadOnly();
    protected void Confirm() => responses.Add("liquidado");
    protected void Reject() => responses.Add("rejeitado");
    public abstract void Process(long cents);
}
public sealed class ThresholdBehavior(long maximum) : PartnerBehavior
{
    public override void Process(long cents) { if (cents <= maximum) Confirm(); else Reject(); }
}

public abstract record Hop;
public sealed record Continue(Func<Hop> Next) : Hop;
public sealed record Finished(int Count) : Hop;
public static class References
{
    public static int Traverse(int start, IReadOnlyDictionary<int,int> links)
    {
        var visited = new HashSet<int>();
        Hop From(int current)
        {
            if (!visited.Add(current)) throw new InvalidDataException("cycle");
            return links.TryGetValue(current, out int next) ? new Continue(() => From(next)) : new Finished(visited.Count);
        }
        Hop step = From(start);
        while (step is Continue more) step = more.Next();
        return ((Finished)step).Count;
    }
}

public sealed class ReceiptReader(Func<string,string> read)
{
    public string Read(string id) => read(id);
}
public sealed class ReceiptExporter(ReceiptReader twin)
{
    public string Export(string id) => string.Join(',', id, twin.Read(id));
}
