using InstantPayments.Lessons.Operations.Topology;

namespace InstantPayments.Lessons.Operations.Tests;

public class TopologyTests
{

    [Fact, Trait("Pattern", "Caching")]
    public void Cached_read_expires_and_cannot_authorize_a_second_payment()
    {
        long now = 0, ledger = 10000;
        var cache = new ReceiptCache<long>(5, () => now);
        Assert.Equal(10000, cache.Read("A", () => ledger));
        ledger -= 8000;
        Assert.True(cache.Read("A", () => ledger) >= 8000);
        Assert.False(ledger >= 8000);
        now = 5;
        Assert.Equal(2000, cache.Read("A", () => ledger));
    }
}
