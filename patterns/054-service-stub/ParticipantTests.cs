using System.Text.Json;
using InstantPayments.Lessons.Core.Contracts;

namespace InstantPayments.Lessons.Core.Tests;

public class ParticipantTests
{
    private static readonly CallContext Context = new("trace-a", DateTimeOffset.UnixEpoch.AddMinutes(1));

    [Fact]
    public void ServiceStubFacesIndependentWireExamples()
    {
        var responses = new Queue<Func<string>>();
        responses.Enqueue(() => throw new TimeoutException());
        responses.Enqueue(() => """{"endToEndId":"E1","amountCents":8000,"status":"rejected","v":2}""");
        var stub = new WireStatusPort(_ => responses.Dequeue()());
        Assert.Throws<TimeoutException>(() => stub.Lookup("E1", Context, default));
        Assert.Equal(Outcome.Rejected, stub.Lookup("E1", Context, default));
        Assert.Throws<JsonException>(() => SettlementReader.Read("""{"id":"E1","amount":80}"""));
    }
}
