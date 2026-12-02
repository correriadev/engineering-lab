using System.Text.Json;
using Pix.Worker;

namespace Pix.Distribution.Tests;

public sealed class EnvelopeContractTests
{
    [Theory]
    [InlineData("historical-v1", true)]
    [InlineData("v1-extra", true)]
    [InlineData("unsupported-v2", false)]
    public void Consumer_reads_historical_and_additive_envelopes_and_quarantines_unknown_version(
        string file, bool supported)
    {
        var json = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "EventFixtures", file + ".json"));
        var envelope = JsonSerializer.Deserialize<PaymentEvent>(json, PaymentEvent.Json)!;
        Assert.Equal(supported, envelope.IsSupported);
        Assert.Equal(Guid.Parse("d4497952-ea26-4dbb-b90a-fe3c97777d16"), envelope.EventId);
        Assert.Equal(Guid.Parse("2deeb8e2-75cb-4903-8adf-3fe24e29142e"), envelope.PaymentId);
    }

    [Fact]
    public void Current_producer_serializes_the_public_v1_contract()
    {
        var eventId = Guid.NewGuid();
        var paymentId = Guid.NewGuid();
        var current = new PaymentEvent(1, eventId, paymentId);
        using var document = JsonDocument.Parse(JsonSerializer.SerializeToUtf8Bytes(current, PaymentEvent.Json));
        var root = document.RootElement;
        Assert.Equal(1, root.GetProperty("version").GetInt32());
        Assert.Equal(eventId, root.GetProperty("eventId").GetGuid());
        Assert.Equal(paymentId, root.GetProperty("paymentId").GetGuid());
        Assert.DoesNotContain("isSupported", root.EnumerateObject().Select(property => property.Name));
    }
}
