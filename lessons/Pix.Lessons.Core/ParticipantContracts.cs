using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pix.Lessons.Core.Contracts;

public enum Outcome { Unknown, Rejected, Settled }
public sealed record ExternalResult(string Id, long Cents, Outcome Outcome);

public static class Boundary
{
    public static Outcome Translate(string code) => code switch
    {
        "SET" => Outcome.Settled,
        "REJ" => Outcome.Rejected,
        _ => Outcome.Unknown
    };

    public static ExternalResult ProviderA(string id, long cents, string code)
        => new(id, cents, Translate(code));

    public static ExternalResult ProviderB(string id, decimal reais, string code) =>
        new(id, Initiation.Money.FromReais(reais).Cents, code switch
        {
            "approved" => Outcome.Settled,
            "denied" => Outcome.Rejected,
            _ => Outcome.Unknown
        });
}

public sealed class DestinationDelegate(Func<string, string> resolve)
{
    public string For(string key) => resolve(key);
}

public sealed record CallContext(string CorrelationId, DateTimeOffset Deadline);
public interface IStatusPort
{
    Outcome Lookup(string id, CallContext context, CancellationToken cancellationToken);
}

public class TracingProxy : DispatchProxy
{
    private IStatusPort target = null!;
    private Action<string> record = null!;
    public static IStatusPort Wrap(IStatusPort target, Action<string> record)
    {
        var port = Create<IStatusPort, TracingProxy>();
        var proxy = (TracingProxy)port;
        proxy.target = target;
        proxy.record = record;
        return port;
    }

    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        ArgumentNullException.ThrowIfNull(targetMethod);
        record(targetMethod.Name);
        try { return targetMethod.Invoke(target, args); }
        catch (TargetInvocationException e) when (e.InnerException is not null)
        {
            ExceptionDispatchInfo.Capture(e.InnerException).Throw();
            throw;
        }
    }
}

public sealed class StatusStub(Func<string, Outcome> query) : IStatusPort
{
    public Outcome Lookup(string id, CallContext context, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return query(id);
    }
}

public sealed record StoredPayment(string Id, long Cents, string InternalReservationKey);
public sealed record PaymentView(string Id, long Cents)
{
    public static PaymentView From(StoredPayment row) => new(row.Id, row.Cents);
}
public sealed record PaymentSummary(Outcome Outcome, string? Receipt);
public sealed class QueryFacade(IStatusPort status, Func<string, string?> receipt)
{
    public PaymentSummary Get(string id, CallContext context) =>
        new(status.Lookup(id, context, CancellationToken.None), receipt(id));
}

public sealed class SettlementGateway(Action<string, long> submit, Func<string, ExternalResult> lookup)
{
    public ExternalResult Send(string id, long cents)
    {
        try { submit(id, cents); }
        catch (TimeoutException) { return lookup(id); }
        return lookup(id);
    }
}

public sealed class ReceiptProxy(Func<string, string> read)
{
    private readonly Dictionary<(string Owner, string Id), string> cache = [];
    public string Get(string owner, string id, string caller)
    {
        if (owner != caller) throw new UnauthorizedAccessException();
        if (!cache.TryGetValue((owner, id), out var result)) cache[(owner, id)] = result = read(id);
        return result;
    }
}

public sealed class VirtualReceipt(string id, Func<string, string> load)
{
    private readonly Lazy<string> document = new(() => load(id));
    public string Id { get; } = id;
    public string Open() => document.Value;
}

public sealed record SettlementWire(
    [property: JsonPropertyName("endToEndId"), JsonRequired] string Id,
    [property: JsonPropertyName("valorCentavos"), JsonRequired] long Cents,
    [property: JsonPropertyName("status"), JsonRequired] string Status);

public static class SettlementReader
{
    public static ExternalResult Read(string payload)
    {
        var wire = JsonSerializer.Deserialize<SettlementWire>(payload) ?? throw new JsonException("Missing result");
        if (string.IsNullOrWhiteSpace(wire.Id) || wire.Cents < 1 || string.IsNullOrWhiteSpace(wire.Status))
            throw new JsonException("Invalid settlement");
        return new(wire.Id, wire.Cents, wire.Status switch
        {
            "liquidado" => Outcome.Settled,
            "rejeitado" => Outcome.Rejected,
            _ => Outcome.Unknown
        });
    }
}

public sealed class WireStatusPort(Func<string, string> fetch) : IStatusPort
{
    public Outcome Lookup(string id, CallContext context, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var result = SettlementReader.Read(fetch(id));
        if (id != result.Id) throw new InvalidDataException("Payment identity mismatch");
        return result.Outcome;
    }
}
