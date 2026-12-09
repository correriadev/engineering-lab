using InstantPayments.Lessons.Core.Policies;

namespace InstantPayments.Lessons.Core.Tests;

public class PolicyTests
{

    [Fact]
    public void FiltererPreservesBaseSetForIndependentQueries()
    {
        var day = new DateOnly(2026, 1, 1);
        Divergence[] source = [new("A", day, "1"), new("B", day.AddDays(1), "2")];
        var original = new Divergences(source);
        Assert.Single(original.Filter(d => d.Participant == "A").Rows);
        Assert.Single(original.Filter(d => d.Date > day).Rows);
        var shared = source.ToList();
        shared.RemoveAll(d => d.Participant != "A");
        Assert.DoesNotContain(shared, d => d.Date > day);
    }
}
