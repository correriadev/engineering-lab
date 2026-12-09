using InstantPayments.Lessons.Core.Policies;
using Policy = InstantPayments.Lessons.Core.Policies.Policies;

namespace InstantPayments.Lessons.Core.Tests;

public class PolicyTests
{
    private static readonly Request SamplePayment = new("P1", "B", 8000);

    [Fact]
    public void CollectingParameterKeepsPaymentId()
    {
        Request[] rows = [SamplePayment with { Cents = 0 }, new("P2", "", 0)];
        var issues = Policy.Validate(rows);
        Assert.Equal(new Issue[] { new("P1", "amount"), new("P2", "amount"), new("P2", "destination") }, issues);
        Assert.Single(issues.Where(i => i.Field == "amount").Select(i => i.Field).Distinct());
    }
}
