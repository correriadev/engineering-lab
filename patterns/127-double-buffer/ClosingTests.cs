using InstantPayments.Lessons.Operations.Closing;

namespace InstantPayments.Lessons.Operations.Tests;

public class ClosingTests
{
    private static Movement[] Example() =>
        [new Credit(1, "A", 8000), new Credit(2, "A", 8000), new Refund(3, "A", 2000), new Credit(1, "A", 8000)];

    [Fact, Trait("Pattern", "Double Buffer")]
    public void Concurrent_reader_sees_previous_snapshot_while_next_is_built()
    {
        var dashboard = new Dashboard();
        dashboard.Refresh(Example()[..1], () => { });
        Snapshot? observed = null;
        dashboard.Refresh(Example()[..2], () => observed = dashboard.Read());
        Assert.Equal(new Snapshot(1, 8000), observed);
        Assert.Equal(new Snapshot(2, 16000), dashboard.Read());
        // One field at a time: a reader interleaved between the two assignments sees a torn close.
        var unsafeFields = (count: 1, net: 8000L);
        unsafeFields.count = 2;
        var betweenWrites = unsafeFields;
        unsafeFields.net = 16000;
        Assert.Equal((2, 8000L), betweenWrites);
    }
}
