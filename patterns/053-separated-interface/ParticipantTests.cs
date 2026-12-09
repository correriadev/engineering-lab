using InstantPayments.Lessons.Core.Contracts;

namespace InstantPayments.Lessons.Core.Tests;

public class ParticipantTests
{
    private static readonly CallContext Context = new("trace-a", DateTimeOffset.UnixEpoch.AddMinutes(1));
    private const string Settled = """{"endToEndId":"E1","amountCents":8000,"status":"settled","newField":true}""";

    [Fact]
    public void SeparatedInterfaceAllowsAlternateImplementations()
    {
        IStatusPort[] ports = [new WireStatusPort(_ => Settled), new StatusStub(_ => Outcome.Settled)];
        foreach (var port in ports)
            Assert.Equal(Outcome.Settled, new QueryFacade(port, _ => null).Get("E1", Context).Outcome);
        // The coupled consumer's signature prevents substituting a wire adapter.
        Func<StatusStub, Outcome> coupled = stub => stub.Lookup("E1", Context, default);
        Assert.False(coupled.Method.GetParameters()[0].ParameterType.IsAssignableFrom(typeof(WireStatusPort)));
    }
}
