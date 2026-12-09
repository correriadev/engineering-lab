using InstantPayments.Lessons.Operations.Closing;

namespace InstantPayments.Lessons.Operations.Tests;

public class ClosingTests
{

    [Fact, Trait("Pattern", "Spatial Partition")]
    public void Near_point_in_adjacent_cell_is_included()
    {
        Point[] points = [new("west", 1, 1), new("east", 10, 1)];
        var map = new SupportMap(points, 10);
        Assert.Equal("east", Assert.Single(map.Within(9, 1, 2)).Name);
        Assert.DoesNotContain(points, p => p.X / 10 == 9 / 10 && Math.Abs(p.X - 9) <= 2);
    }
}
