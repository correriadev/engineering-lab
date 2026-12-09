using InstantPayments.Lessons.Operations.Portal;

namespace InstantPayments.Lessons.Operations.Tests;

public class PortalTests
{
    private static readonly PaymentView Pending = new("p1","accepted",8000,1);

    [Fact, Trait("Pattern", "Model-View-Controller (MVC)")]
    public void Both_receipt_formats_preserve_controller_model_status()
    {
        var mvc = new ReceiptController(_ => Pending);
        Assert.Equal("p1/accepted",mvc.Render("p1",p => p.Id+"/"+p.Status));
        Assert.Equal("accepted",mvc.Render("p1",p => p.Status));
        Assert.Equal("settled",mvc.Render("p1",p => p.Cents > 0 ? "settled" : p.Status));
    }
}
