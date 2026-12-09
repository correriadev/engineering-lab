using System.Globalization;
using InstantPayments.Lessons.Operations.Portal;

namespace InstantPayments.Lessons.Operations.Tests;

public class PortalTests
{
    private static readonly PaymentView Pending = new("p1","accepted",8000,1);

    [Theory, InlineData(1L,"0,01"), InlineData(123456789L,"1.234.567,89"), Trait("Pattern", "Template View")]
    public void Receipt_template_handles_brazilian_cents_without_reading_rendered_money(long cents,string expected)
    {
        var view = Pending with { Cents = cents };
        Assert.Contains(expected,ReceiptFormat.Render(view));
        Assert.False(long.TryParse(ReceiptFormat.Money(cents),NumberStyles.Integer,CultureInfo.InvariantCulture,out _));
        Assert.Equal(cents,view.Cents);
    }
}
