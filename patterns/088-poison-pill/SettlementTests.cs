using InstantPayments.Lessons.Core.Settlement;

namespace InstantPayments.Lessons.Core.Tests;

public sealed class SettlementTests
{

    [Fact]
    public void PoisonPillDrainsAcceptedWorkBeforeStopping()
    {
        var worker = new ExportWorker();
        worker.Submit("P1"); worker.Submit("P2"); worker.Close();
        Assert.False(worker.Submit("P3"));
        Assert.Equal(new[] { "P1", "P2" }, worker.Drain());
        var loose = new Queue<ExportItem>([new ExportItem.Payment("P1"), new ExportItem.Stop(), new ExportItem.Payment("P2")]);
        while (loose.Dequeue() is not ExportItem.Stop) { }
        Assert.IsType<ExportItem.Payment>(Assert.Single(loose));
    }
}
