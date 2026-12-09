using InstantPayments.Lessons.Core.Contracts;

namespace InstantPayments.Lessons.Core.Tests;

public class ParticipantTests
{
    private static readonly CallContext Context = new("trace-a", DateTimeOffset.UnixEpoch.AddMinutes(1));

    [Fact]
    public void FacadeExposesMissingReceipt()
    {
        var summary = new QueryFacade(new StatusStub(_ => Outcome.Settled), _ => null).Get("E1", Context);
        Assert.Equal(Outcome.Settled, summary.Outcome);
        Assert.Null(summary.Receipt);
        var fabricated = summary with { Receipt = summary.Receipt ?? "received" };
        Assert.NotNull(fabricated.Receipt);
    }
}
