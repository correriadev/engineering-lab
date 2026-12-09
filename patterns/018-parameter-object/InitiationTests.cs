using InstantPayments.Lessons.Core.Initiation;

namespace InstantPayments.Lessons.Core.Tests;

public class InitiationTests
{
    private static readonly Transfer Sample = new(new(new("a")), new(new("b")), new(8000));

    [Fact]
    public void ParameterObjectKeepsTheRolesDistinct()
    {
        var intent = new Transfer(Amount: new(8000), To: Sample.To, From: Sample.From);
        Assert.Equal("A", intent.From.Account.Value);
        static string LegacyDebit(string payer, string recipient, string cents) => $"{payer}:{cents}";
        Assert.Equal("B:8000", LegacyDebit(Sample.To.Account.Value, Sample.From.Account.Value, "8000"));
        Assert.Contains("CS1503", ConsumerCompiler.Errors(
            "new Transfer(new Recipient(new(\"A\")), new Recipient(new(\"B\")), new Money(8000))"));
    }
}
