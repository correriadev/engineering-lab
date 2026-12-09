using InstantPayments.Lessons.Operations.Closing;

namespace InstantPayments.Lessons.Operations.Tests;

public class ClosingTests
{
    private static Movement[] Example() =>
        [new Credit(1, "A", 8000), new Credit(2, "A", 8000), new Refund(3, "A", 2000), new Credit(1, "A", 8000)];

    [Fact, Trait("Pattern", "Composite")]
    public void Nested_batch_cannot_charge_same_payment_twice()
    {
        var leaf = new Batch(new Item(Example()[0]));
        var report = new Batch(leaf, new Batch(leaf, new Item(Example()[2])));
        Assert.Equal(6000, report.Close());
        Assert.Equal(14000, report.Items().Sum(m => m.Accept(new Net())));
    }
}
