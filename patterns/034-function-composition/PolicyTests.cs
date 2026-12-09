using InstantPayments.Lessons.Core.Policies;

namespace InstantPayments.Lessons.Core.Tests;

public class PolicyTests
{

    [Fact]
    public void FunctionCompositionDoesNotChangeTheMonetaryUnit()
    {
        Func<string, string> normalize = raw => raw.Trim();
        var parse = normalize.Then<string, string, long>(long.Parse).Then(n => new Request("P", "B", n));
        Assert.Equal(8000, parse(" 8000 ").Cents);
        Assert.Throws<FormatException>(() => parse(" "));
        var wrong = normalize.Then(raw => long.Parse(raw) / 100);
        Assert.Equal(80, wrong(" 8000 "));
    }
}
