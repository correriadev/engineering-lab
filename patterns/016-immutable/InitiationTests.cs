using InstantPayments.Lessons.Core.Initiation;

namespace InstantPayments.Lessons.Core.Tests;

public class InitiationTests
{
    private static readonly Transfer Sample = new(new(new("a")), new(new("b")), new(8000));

    [Fact]
    public void ImmutableSnapshotKeepsPriorAmount()
    {
        var updated = Sample with { Amount = new(300) };
        Assert.Equal(8000, Sample.Amount.Cents);
        Assert.Equal(300, updated.Amount.Cents);
        var live = new MutableAmount { Cents = 8000 };
        var reader = live;
        live.Cents = 300;
        Assert.Equal(300, reader.Cents);
    }
    private sealed class MutableAmount { public long Cents { get; set; } }
}
