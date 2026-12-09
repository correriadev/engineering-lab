using InstantPayments.Lessons.Core.Contracts;

namespace InstantPayments.Lessons.Core.Tests;

public class ParticipantTests
{

    [Fact]
    public void GatewayLooksUpIdentityAfterLostResponse()
    {
        var external = new Dictionary<string, ExternalResult>();
        void CommitThenLoseResponse(string id, long cents)
        {
            external.TryAdd(id, new(id, cents, Outcome.Settled));
            throw new TimeoutException();
        }
        var gateway = new SettlementGateway(CommitThenLoseResponse, id => external[id]);
        gateway.Send("E1", 8000);
        gateway.Send("E1", 8000);
        Assert.Single(external);
        gateway.Send(Guid.NewGuid().ToString(), 8000);
        Assert.Equal(16000, external.Values.Sum(p => p.Cents));
    }
}
