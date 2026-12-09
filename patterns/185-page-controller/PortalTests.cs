using InstantPayments.Lessons.Operations.Portal;

namespace InstantPayments.Lessons.Operations.Tests;

public class PortalTests
{

    [Fact, Trait("Pattern", "Page Controller")]
    public void Divergence_page_validates_identity_before_delegating()
    {
        var controller = new DivergencePage(id => $"audit/{id}");
        Assert.Throws<ArgumentException>(() => controller.Open(" ")); Assert.Equal("audit/p1",controller.Open("p1"));
        string CopiedRoute(string id) => "audit/" + id.Trim();
        Assert.Equal("audit/",CopiedRoute(" "));
    }
}
