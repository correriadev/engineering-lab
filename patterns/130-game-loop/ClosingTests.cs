using InstantPayments.Lessons.Operations.Closing;

namespace InstantPayments.Lessons.Operations.Tests;

public class ClosingTests
{

    [Fact, Trait("Pattern", "Game Loop")]
    public void Three_virtual_ticks_do_not_depend_on_wall_time()
    {
        var clock = new SettlementClock();
        var settled = false;
        var wall = DateTimeOffset.UnixEpoch;
        var due = wall.AddMinutes(1);
        clock.After(3, () => settled = true);
        clock.Step(); clock.Step();
        Assert.False(settled);
        clock.Step();
        Assert.True(settled);
        bool WallClockFixture(DateTimeOffset instant) => instant >= due;
        Assert.False(WallClockFixture(wall)); Assert.True(WallClockFixture(wall.AddMinutes(1)));
    }
}
