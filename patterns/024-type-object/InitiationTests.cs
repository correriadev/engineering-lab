using InstantPayments.Lessons.Core.Initiation;

namespace InstantPayments.Lessons.Core.Tests;

public class InitiationTests
{
    private static readonly Transfer Sample = new(new(new("a")), new(new("b")), new(8000));

    [Fact]
    public void TypeObjectAddsChannelWithItsOwnLimit()
    {
        var channels = new ChannelCatalog([new("app", 9000), new("kiosk", 2000)]);
        Assert.True(channels["app"].Accepts(Sample.Amount));
        Assert.False(channels["kiosk"].Accepts(Sample.Amount));
        static long AmbiguousLimit(bool app, bool kiosk) => app ? 9000 : kiosk ? 2000 : 0;
        Assert.True(AmbiguousLimit(true, true) >= Sample.Amount.Cents);
    }
}
