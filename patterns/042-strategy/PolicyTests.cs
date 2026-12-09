using InstantPayments.Lessons.Core.Policies;
using Policy = InstantPayments.Lessons.Core.Policies.Policies;

namespace InstantPayments.Lessons.Core.Tests;

public class PolicyTests
{
    private static readonly Request SamplePayment = new("P1", "B", 8000);

    [Fact]
    public void StrategyReplacesWholeAuthorizationPolicy()
    {
        var businessDay = new LimitService(Policy.AtMost(10000));
        var holiday = new LimitService(Policy.AtMost(2000));
        Assert.True(businessDay.MayReserve(SamplePayment));
        Assert.False(holiday.MayReserve(SamplePayment));
        // The older mobile handler recognizes only "night". The portal gained the new holiday policy.
        static bool Mobile(string profile, Request r) => r.Cents <= (profile == "night" ? 2000 : 10000);
        static bool Portal(string profile, Request r) => r.Cents <= (profile is "night" or "holiday" ? 2000 : 10000);
        Assert.True(Mobile("holiday", SamplePayment));
        Assert.False(Portal("holiday", SamplePayment));
    }
}
