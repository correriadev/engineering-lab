using InstantPayments.Lessons.Operations.Closing;

namespace InstantPayments.Lessons.Operations.Tests;

public class ClosingTests
{
    private static Movement[] Example() =>
        [new Credit(1, "A", 8000), new Credit(2, "A", 8000), new Refund(3, "A", 2000), new Credit(1, "A", 8000)];

    [Fact, Trait("Pattern", "Double Dispatch")]
    public void Movement_and_analysis_types_change_the_computed_value()
    {
        Movement refund = Example()[2];
        Assert.Equal(-2000, refund.Accept(new Net()));
        Assert.Equal(2000, refund.Accept(new GrossVolume()));
        static long GenericAmount(Movement value) => value.Amount;
        Assert.NotEqual(refund.Accept(new Net()), GenericAmount(refund));
    }
}
