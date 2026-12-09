using InstantPayments.Lessons.Core.Initiation;

namespace InstantPayments.Lessons.Core.Tests;

public class InitiationTests
{
    private sealed class MutableAmount { public long Cents { get; set; } }

    [Fact]
    public void PrivateClassDataProtectsReservation()
    {
        var hold = new Reservation(100);
        hold.Hold(80);
        Assert.Throws<ArgumentOutOfRangeException>(() => hold.Hold(21));
        Assert.Equal(20, hold.Available);
        var exposed = new MutableAmount { Cents = 80 };
        exposed.Cents = -80;
        Assert.True(100 - exposed.Cents > 100);
    }
}
