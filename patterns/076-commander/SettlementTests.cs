using InstantPayments.Lessons.Core.Settlement;

namespace InstantPayments.Lessons.Core.Tests;

public sealed class SettlementTests
{

    [Fact]
    public void CommanderResumesFromRecordedStep()
    {
        int sends = 0;
        void Send(string _) { sends++; throw new TimeoutException(); }
        var checkpoints = new Dictionary<string, Phase>();
        Assert.Equal(Phase.Pending, new SettlementCoordinator(checkpoints, Send, _ => Phase.Settled).Run("P1"));
        Assert.Equal(Phase.Settled, new SettlementCoordinator(checkpoints, Send, _ => Phase.Settled).Run("P1"));
        Assert.Equal(1, sends);
        new SettlementCoordinator(new Dictionary<string, Phase>(), Send, _ => Phase.Settled).Run("P1");
        Assert.Equal(2, sends);
    }
}
