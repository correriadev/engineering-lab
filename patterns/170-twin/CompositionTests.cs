using InstantPayments.Lessons.Operations.Composition;

namespace InstantPayments.Lessons.Operations.Tests;

public class CompositionTests
{

    [Fact, Trait("Pattern", "Twin")]
    public void Reader_and_exporter_share_one_source_of_receipt_status()
    {
        string current = "accepted"; var reader = new ReceiptReader(_ => current);
        var exporter = new ReceiptExporter(reader); var disconnected = new ReceiptExporter(new(_ => "accepted"));
        current = "settled"; Assert.Equal("p,settled", exporter.Export("p"));
        Assert.Equal("p,accepted",disconnected.Export("p"));
    }
}
