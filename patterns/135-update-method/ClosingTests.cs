using InstantPayments.Lessons.Operations.Closing;

namespace InstantPayments.Lessons.Operations.Tests;

public class ClosingTests
{

    [Fact, Trait("Pattern", "Update Method")]
    public void Reordering_entities_preserves_due_payments()
    {
        SimPayment[] entities = [new(1, 3, false), new(2, 1, false)];
        static int[] Due(IEnumerable<SimPayment> items) => items.Select(p => p.Update(1))
            .Where(p => p.Settled).Select(p => p.Id).ToArray();
        Assert.Equal(new[] { 2 }, Due(entities));
        Assert.Equal(Due(entities), Due(entities.Reverse()));
        static int[] PositionBased(IEnumerable<SimPayment> items, int elapsed) =>
            items.Select((p,index) => (p,index)).Where(x => x.index < elapsed).Select(x => x.p.Id).ToArray();
        Assert.Equal(new[] { 1 }, PositionBased(entities,1));
        Assert.Equal(new[] { 2 }, PositionBased(entities.Reverse(),1));
    }
}
