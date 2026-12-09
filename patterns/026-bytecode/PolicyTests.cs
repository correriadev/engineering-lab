using InstantPayments.Lessons.Core.Policies;

namespace InstantPayments.Lessons.Core.Tests;

public class PolicyTests
{

    [Fact]
    public void BytecodeRejectsUnknownOpcode()
    {
        var expr = RuleLanguage.Parse("positive & <=8000");
        foreach (var amount in new long[] { 0, 1, 7999, 8000, 8001 })
            Assert.Equal(expr.Evaluate(amount), RuleLanguage.Run(expr.Compile(), amount));
        var invalid = new Instruction("omitted-check");
        Assert.Throws<FormatException>(() => RuleLanguage.Run([invalid], 100000));
        // A permissive interpreter treats every instruction outside its table as true.
        static bool Permissive(Instruction op, long cents) => op.Op != "atMost" || cents <= op.Limit;
        Assert.True(Permissive(invalid, 100000));
    }
}
