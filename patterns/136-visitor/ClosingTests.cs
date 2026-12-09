using InstantPayments.Lessons.Operations.Closing;

namespace InstantPayments.Lessons.Operations.Tests;

public class ClosingTests
{
    private static Movement[] Example() =>
        [new Credit(1, "A", 8000), new Credit(2, "A", 8000), new Refund(3, "A", 2000), new Credit(1, "A", 8000)];

    [Fact, Trait("Pattern", "Visitor")]
    public void Financial_audit_accounts_for_every_movement_type()
    {
        var events = Example()[..3];
        Assert.Equal(14000, events.Sum(m => m.Accept(new Net())));
        Assert.Equal(16000, events.OfType<Credit>().Sum(c => c.Amount));
    }
}
