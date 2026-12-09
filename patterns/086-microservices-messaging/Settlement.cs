using System.Text.Json;

namespace InstantPayments.Lessons.Core.Settlement;

public enum Phase { Accepted, Pending, Settled, Rejected }
public sealed record Change(string EventId, string PaymentId, Phase Phase, long Cents);

public static class Envelope
{
    public static Change Read(string json)
    {
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        var v = root.GetProperty("v").GetInt32();
        var id = v switch
        {
            1 => root.GetProperty("id").GetString(),
            2 => root.GetProperty("eventId").GetString(),
            _ => throw new InvalidDataException("Unsupported envelope version")
        };
        if (string.IsNullOrWhiteSpace(id)) throw new InvalidDataException("Missing event identity");
        return new(id, root.GetProperty("payment").GetString()!, Phase.Settled, root.GetProperty("cents").GetInt64());
    }
}
