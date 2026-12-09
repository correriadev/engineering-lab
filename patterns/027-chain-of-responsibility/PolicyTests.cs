using Pix.Lessons.Core.Policies;
using Policy = Pix.Lessons.Core.Policies.Policies;

namespace Pix.Lessons.Core.Tests;

public class PolicyTests
{
    private static readonly Request Pix = new("P1", "B", 8000);

    [Fact]
    public void ChainOfResponsibilityMustVisitTheLimitCheck()
    {
        var limit = new Check(Policy.AtMost(8000), "limit");
        var balance = new Check(Policy.AtMost(10000), "funds", limit);
        var first = new Check(r => r.Cents > 0, "amount", balance);
        Assert.Null(first.Review(Pix));
        Assert.Equal("limit", first.Review(Pix with { Cents = 8001 }));
        Assert.Null(new Check(Policy.AtMost(10000), "funds").Review(Pix with { Cents = 8001 }));
    }
}
