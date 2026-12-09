using System.Text.Json;
using System.Text.Json.Serialization;

namespace InstantPayments.Lessons.Core.Contracts;

public enum Outcome { Unknown, Rejected, Settled }
public sealed record ExternalResult(string Id, long Cents, Outcome Outcome);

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
