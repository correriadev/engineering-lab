using Pix.Lessons.Core.Policies;
using Policy = Pix.Lessons.Core.Policies.Policies;

namespace Pix.Lessons.Core.Tests;

public class PolicyTests
{
    private static readonly Request Pix = new("P1", "B", 8000);

    [Theory]
    [InlineData(7999, true)]
    [InlineData(8000, true)]
    [InlineData(8001, false)]
    public void SpecificationKeepsApiAndWorkerAligned(long cents, bool expected)
    {
        var request = Pix with { Cents = cents };
        Assert.Equal(expected, Policy.Eligible(8000)(request));
        if (cents == 8000) Assert.NotEqual(expected, request.Cents < 8000);
    }
}
