using Pix.Lessons.Core.Policies;
using Policy = Pix.Lessons.Core.Policies.Policies;

namespace Pix.Lessons.Core.Tests;

public class PolicyTests
{
    private static readonly Request Pix = new("P1", "B", 8000);

    [Fact]
    public void RuleEngineCanExplainPriorVersion()
    {
        var book = new RuleBook(new Dictionary<int, IReadOnlyList<Func<Request, bool>>>
        {
            [1] = [Policy.AtMost(10000)],
            [2] = [Policy.AtMost(5000)]
        });
        var decision = book.Evaluate(1, Pix);
        Assert.Equal(decision, book.Evaluate(decision.PolicyVersion, Pix));
        Assert.False(book.Evaluate(2, Pix).Allowed);
        Assert.True(decision.Allowed);
    }
}
