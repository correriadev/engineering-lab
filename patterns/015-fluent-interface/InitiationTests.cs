using InstantPayments.Lessons.Core.Initiation;

namespace InstantPayments.Lessons.Core.Tests;

public class InitiationTests
{
    private static readonly Transfer Sample = new(new(new("a")), new(new("b")), new(8000));

    [Fact]
    public void FluentInterfaceRejectsMissingAmount()
    {
        var draft = new FluentPayment().From(Sample.From).To(Sample.To);
        Assert.Throws<InvalidOperationException>(() => draft.Build());
        Assert.Equal(Sample, draft.Pay(new(8000)).Build());
        static Transfer DefaultAmount(Payer p, Recipient r, Money money = default) => new(p, r, money);
        Assert.Equal(0, DefaultAmount(Sample.From, Sample.To).Amount.Cents);
    }
}
