using InstantPayments.Lessons.Operations.Closing;

namespace InstantPayments.Lessons.Operations.Tests;

public class ClosingTests
{
    private static Movement[] Example() =>
        [new Credit(1, "A", 8000), new Credit(2, "A", 8000), new Refund(3, "A", 2000), new Credit(1, "A", 8000)];

    [Fact, Trait("Pattern", "Collection Pipeline")]
    public void Distinct_identity_preserves_independent_equal_amounts()
    {
        var rows = Example();
        Assert.Equal(14000, ClosingLedger.ByAccount(rows)["A"]);
        Assert.Equal(6000, rows.DistinctBy(m => m.Amount).Sum(m => m.Accept(new Net())));
    }
}
