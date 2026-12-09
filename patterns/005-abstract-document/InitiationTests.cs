using InstantPayments.Lessons.Core.Initiation;

namespace InstantPayments.Lessons.Core.Tests;

public class InitiationTests
{

    [Fact]
    public void AbstractDocumentReadsOlderReceipt()
    {
        var old = new ReceiptDocument(new(8000), new Dictionary<string, object>());
        var next = new ReceiptDocument(old.Amount, new Dictionary<string, object> { ["channel"] = "app" });
        Assert.Null(old.Optional<string>("channel"));
        Assert.Equal("app", next.Optional<string>("channel"));
        var untyped = new Dictionary<string, object> { ["amount"] = "8000" };
        Assert.Throws<InvalidCastException>(() => (long)untyped["amount"]);
    }
}
