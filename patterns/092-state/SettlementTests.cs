using InstantPayments.Lessons.Core.Settlement;

namespace InstantPayments.Lessons.Core.Tests;

public sealed class SettlementTests
{

    [Fact]
    public void StateRejectsLateTransitionFromTerminalOutcome()
    {
        var state = new PaymentState();
        Phase[] arrivals = [Phase.Pending, Phase.Settled, Phase.Pending];
        foreach (var phase in arrivals) state.Accept(phase);
        Assert.Equal(Phase.Settled, state.Current);
        Assert.Equal(Phase.Pending, arrivals.Last());
    }
}
