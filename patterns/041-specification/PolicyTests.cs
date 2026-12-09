using InstantPayments.Lessons.Core.Policies;
using Policy = InstantPayments.Lessons.Core.Policies.Policies;

namespace InstantPayments.Lessons.Core.Tests;

public class PolicyTests
{
    private static readonly Request SamplePayment = new("P1", "B", 8000);

    [Theory]
    [InlineData(7999, true)]
    [InlineData(8000, true)]
    [InlineData(8001, false)]
    public void SpecificationKeepsApiAndWorkerAligned(long cents, bool expected)
    {
        var request = SamplePayment with { Cents = cents };
        Assert.Equal(expected, Policy.Eligible(8000)(request));
        if (cents == 8000) Assert.NotEqual(expected, request.Cents < 8000);
    }
}
