using InstantPayments.Lessons.Core.Policies;

namespace InstantPayments.Lessons.Core.Tests;

public class PolicyTests
{

    [Fact]
    public void InterpreterRespectsGrouping()
    {
        const long amount = 8000;
        Assert.True(RuleLanguage.Parse("positive | <=9000 & <=10").Evaluate(amount));
        Assert.False(RuleLanguage.Parse("(positive | <=9000) & <=10").Evaluate(amount));
        static bool LeftToRight(long n) => (n > 0 || n <= 9000) && n <= 10;
        Assert.False(LeftToRight(amount));
    }
}
