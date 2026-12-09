using InstantPayments.Lessons.Operations.Portal;

namespace InstantPayments.Lessons.Operations.Tests;

public class PortalTests
{
    private static readonly PaymentView Pending = new("p1","accepted",8000,1);

    [Fact, Trait("Pattern", "View Helper")]
    public void Formatting_changes_neither_instant_nor_financial_state()
    {
        var instant = new DateTimeOffset(2024,1,1,12,30,0,TimeSpan.Zero);
        Assert.Equal("09:30",ReceiptFormat.Time(instant,TimeSpan.FromHours(-3)));
        Assert.Contains("80,00",ReceiptFormat.Money(Pending.Cents)); Assert.Equal("accepted",Pending.Status);
        PaymentView Impure(PaymentView input) => input with { Status = "settled" };
        Assert.NotEqual(Pending.Status,Impure(Pending).Status);
    }
}
