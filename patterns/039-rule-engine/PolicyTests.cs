using InstantPayments.Lessons.Core.Policies;
using Policy = InstantPayments.Lessons.Core.Policies.Policies;

namespace InstantPayments.Lessons.Core.Tests;

public class PolicyTests
{
    private static readonly Request SamplePayment = new("P1", "B", 8000);

    [Fact]
    public void RuleEngineCanExplainPriorVersion()
    {
        var book = new RuleBook(new Dictionary<int, IReadOnlyList<Func<Request, bool>>>
        {
            [1] = [Policy.AtMost(10000)],
            [2] = [Policy.AtMost(5000)]
        });
        var decision = book.Evaluate(1, SamplePayment);
        Assert.Equal(decision, book.Evaluate(decision.PolicyVersion, SamplePayment));
        Assert.False(book.Evaluate(2, SamplePayment).Allowed);
        Assert.True(decision.Allowed);
    }
}
