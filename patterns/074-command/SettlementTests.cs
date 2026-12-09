using InstantPayments.Lessons.Core.Settlement;

namespace InstantPayments.Lessons.Core.Tests;

public sealed class SettlementTests
{

    [Fact]
    public void CommandKeepsIdentityAcrossRetry()
    {
        var effects = new Dictionary<string, long>();
        var original = new TransferCommand("intent-1", 8000);
        Assert.True(original.Execute(effects));
        Assert.False(original.Execute(effects));
        (original with { IntentId = Guid.NewGuid().ToString() }).Execute(effects);
        Assert.Equal(16000, effects.Values.Sum());
    }
}
