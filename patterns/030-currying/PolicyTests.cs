using InstantPayments.Lessons.Core.Policies;
using Policy = InstantPayments.Lessons.Core.Policies.Policies;

namespace InstantPayments.Lessons.Core.Tests;

public class PolicyTests
{
    private static readonly Request SamplePayment = new("P1", "B", 8000);

    [Fact]
    public void CurryingKeepsProfileLimitStable()
    {
        var daytime = Policy.AtMost(10000);
        var overnight = Policy.AtMost(2000);
        Assert.True(daytime(SamplePayment));
        Assert.False(overnight(SamplePayment));
        var mutableLimit = 10000L;
        bool BoundToShared(Request r) => r.Cents <= mutableLimit;
        mutableLimit = 2000;
        Assert.False(BoundToShared(SamplePayment));
    }
}
