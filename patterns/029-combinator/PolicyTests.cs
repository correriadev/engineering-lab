using InstantPayments.Lessons.Core.Policies;
using Policy = InstantPayments.Lessons.Core.Policies.Policies;

namespace InstantPayments.Lessons.Core.Tests;

public class PolicyTests
{
    private static readonly Request SamplePayment = new("P1", "B", 8000);

    [Fact]
    public void CombinatorPreservesAllRequiredPredicates()
    {
        var allowed = Policy.Eligible(8000);
        foreach (var active in new[] { false, true })
            foreach (var cents in new long[] { 0, 1, 8001 })
                foreach (var dest in new[] { "", "B" })
                    Assert.Equal(active && cents == 1 && dest == "B", allowed(new("P", dest, cents, active)));
        static bool Leaky(Request r) => (r.Active && r.Cents > 0) || r.Destination.Length > 0;
        var inactive = SamplePayment with { Active = false };
        Assert.True(Leaky(inactive));
        Assert.False(allowed(inactive));
    }
}
