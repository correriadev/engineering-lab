using System.Text.Json;
using System.Text.Json.Serialization;

namespace InstantPayments.Lessons.Core.Contracts;

public enum Outcome { Unknown, Rejected, Settled }
public sealed record ExternalResult(string Id, long Cents, Outcome Outcome);

public sealed record CallContext(string CorrelationId, DateTimeOffset Deadline);
public interface IStatusPort
{
    Outcome Lookup(string id, CallContext context, CancellationToken cancellationToken);
}

public sealed class StatusStub(Func<string, Outcome> query) : IStatusPort
{
    public Outcome Lookup(string id, CallContext context, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return query(id);
    }
}
public sealed record PaymentSummary(Outcome Outcome, string? Receipt);
public sealed class QueryFacade(IStatusPort status, Func<string, string?> receipt)
{
    public PaymentSummary Get(string id, CallContext context) =>
        new(status.Lookup(id, context, CancellationToken.None), receipt(id));
}

public sealed record SettlementWire(
    [property: JsonPropertyName("endToEndId"), JsonRequired] string Id,
    [property: JsonPropertyName("amountCents"), JsonRequired] long Cents,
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
            "settled" => Outcome.Settled,
            "rejected" => Outcome.Rejected,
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
