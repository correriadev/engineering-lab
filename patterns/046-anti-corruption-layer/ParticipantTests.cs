using InstantPayments.Lessons.Core.Contracts;

namespace InstantPayments.Lessons.Core.Tests;

public class ParticipantTests
{

    [Fact]
    public void AntiCorruptionLayerNormalizesBothProviders()
    {
        var one = Boundary.ProviderA("E1", 8000, "SET");
        var two = Boundary.ProviderB("E1", 80.00m, "approved");
        Assert.Equal(one, two);
        Assert.NotEqual(two.Outcome, Boundary.Translate("approved"));
    }
}
