using InstantPayments.Lessons.Operations.Composition;

namespace InstantPayments.Lessons.Operations.Tests;

public class CompositionTests
{

    [Fact, Trait("Pattern", "Singleton")]
    public void Shared_codebook_is_immutable_but_process_dedup_disappears_on_restart()
    {
        Assert.Same(StatusCatalog.Instance, StatusCatalog.Instance); Assert.Equal("rejected", StatusCatalog.Instance.Decode(1));
        var firstHost = new HashSet<string>(); Assert.True(firstHost.Add("p")); Assert.False(firstHost.Add("p"));
        var restarted = new HashSet<string>(); Assert.True(restarted.Add("p"));
    }
}
