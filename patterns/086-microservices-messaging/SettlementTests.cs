using InstantPayments.Lessons.Core.Settlement;

namespace InstantPayments.Lessons.Core.Tests;

public sealed class SettlementTests
{

    [Fact]
    public void MicroservicesMessagingPreservesIdentityAcrossVersions()
    {
        const string v1 = """{"v":1,"id":"E1","payment":"P1","cents":8000}""";
        const string v2 = """{"v":2,"eventId":"E1","payment":"P1","cents":8000,"extra":true}""";
        Assert.Equal(Envelope.Read(v1), Envelope.Read(v2));
        var deliveryOne = (Envelope.Read(v1), DateTimeOffset.UnixEpoch);
        var deliveryTwo = (Envelope.Read(v2), DateTimeOffset.UnixEpoch.AddSeconds(1));
        Assert.NotEqual(deliveryOne, deliveryTwo);
    }
}
