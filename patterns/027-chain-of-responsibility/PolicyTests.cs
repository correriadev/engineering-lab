using InstantPayments.Lessons.Core.Policies;
using Policy = InstantPayments.Lessons.Core.Policies.Policies;

namespace InstantPayments.Lessons.Core.Tests;

public class PolicyTests
{
    private static readonly Request SamplePayment = new("P1", "B", 8000);

    [Fact]
    public void ChainOfResponsibilityMustVisitTheLimitCheck()
    {
        var limit = new Check(Policy.AtMost(8000), "limit");
        var balance = new Check(Policy.AtMost(10000), "funds", limit);
        var first = new Check(r => r.Cents > 0, "amount", balance);
        Assert.Null(first.Review(SamplePayment));
        Assert.Equal("limit", first.Review(SamplePayment with { Cents = 8001 }));
        Assert.Null(new Check(Policy.AtMost(10000), "funds").Review(SamplePayment with { Cents = 8001 }));
    }
}
