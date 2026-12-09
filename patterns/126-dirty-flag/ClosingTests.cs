using InstantPayments.Lessons.Operations.Closing;

namespace InstantPayments.Lessons.Operations.Tests;

public class ClosingTests
{
    private static Movement[] Example() =>
        [new Credit(1, "A", 8000), new Credit(2, "A", 8000), new Refund(3, "A", 2000), new Credit(1, "A", 8000)];

    [Fact, Trait("Pattern", "Dirty Flag")]
    public void Refund_invalidates_a_previously_materialized_total()
    {
        var statement = new Statement();
        statement.Apply(Example()[0]);
        var raw = new List<Movement> { Example()[0] };
        long? unsafeCache = null;
        long UnsafeRead() => unsafeCache ??= ClosingLedger.ByAccount(raw).Values.Sum();
        Assert.Equal(8000, statement.Total); Assert.Equal(8000,UnsafeRead());
        statement.Apply(Example()[2]); raw.Add(Example()[2]);
        Assert.Equal(6000, statement.Total);
        Assert.Equal(8000, UnsafeRead());
    }
}
