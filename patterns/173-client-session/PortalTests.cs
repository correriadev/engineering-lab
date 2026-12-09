using System.Text.Json;
using InstantPayments.Lessons.Operations.Portal;

namespace InstantPayments.Lessons.Operations.Tests;

public class PortalTests
{

    [Fact, Trait("Pattern", "Client Session")]
    public void Browser_draft_must_be_revalidated_against_server_balance()
    {
        string cached = JsonSerializer.Serialize(new Draft("p",8000));
        Assert.Throws<InvalidOperationException>(() => BrowserDrafts.Restore(cached,2000));
        Assert.Equal(8000,BrowserDrafts.Restore(cached,10000).Amount);
        var trustedClaim = JsonSerializer.Deserialize<Draft>(cached)!; Assert.True(trustedClaim.Amount > 2000);
    }
}
