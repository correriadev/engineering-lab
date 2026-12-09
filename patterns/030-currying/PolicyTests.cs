using Pix.Lessons.Core.Policies;
using Policy = Pix.Lessons.Core.Policies.Policies;

namespace Pix.Lessons.Core.Tests;

public class PolicyTests
{
    private static readonly Request Pix = new("P1", "B", 8000);

    [Fact]
    public void CurryingKeepsProfileLimitStable()
    {
        var daytime = Policy.AtMost(10000);
        var overnight = Policy.AtMost(2000);
        Assert.True(daytime(Pix));
        Assert.False(overnight(Pix));
        var mutableLimit = 10000L;
        bool BoundToShared(Request r) => r.Cents <= mutableLimit;
        mutableLimit = 2000;
        Assert.False(BoundToShared(Pix));
    }
}
