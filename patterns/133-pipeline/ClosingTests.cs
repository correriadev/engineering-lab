using InstantPayments.Lessons.Operations.Closing;

namespace InstantPayments.Lessons.Operations.Tests;

public class ClosingTests
{

    [Fact, Trait("Pattern", "Pipeline")]
    public void Malformed_last_row_cannot_publish_an_incomplete_close()
    {
        var published = new List<long>();
        string[] rows = ["8000", "-2000", "invalid"];
        Assert.Throws<FormatException>(() => ClosingLedger.Import(rows, published.Add));
        Assert.Empty(published);
        long running = 0;
        Assert.Throws<FormatException>(() =>
        {
            foreach (var row in rows) published.Add(running += long.Parse(row));
        });
        Assert.Equal(new long[] { 8000, 6000 }, published);
    }
}
