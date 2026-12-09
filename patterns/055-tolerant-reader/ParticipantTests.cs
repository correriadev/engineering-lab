using System.Text.Json;
using InstantPayments.Lessons.Core.Contracts;

namespace InstantPayments.Lessons.Core.Tests;

public class ParticipantTests
{
    private const string Settled = """{"endToEndId":"E1","amountCents":8000,"status":"settled","newField":true}""";

    [Fact]
    public void TolerantReaderAcceptsExtrasRequiresIdentity()
    {
        Assert.Equal(Outcome.Settled, SettlementReader.Read(Settled).Outcome);
        const string missing = """{"amountCents":8000,"status":"settled"}""";
        Assert.Throws<JsonException>(() => SettlementReader.Read(missing));
        using var loose = JsonDocument.Parse(missing);
        Assert.Equal("settled", loose.RootElement.GetProperty("status").GetString());
    }
}
