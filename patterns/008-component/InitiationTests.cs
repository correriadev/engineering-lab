using InstantPayments.Lessons.Core.Initiation;

namespace InstantPayments.Lessons.Core.Tests;

public class InitiationTests
{
    private static readonly Transfer Sample = new(new(new("a")), new(new("b")), new(8000));

    [Fact]
    public void ComponentCanAdvanceClockWithoutSending()
    {
        var now = DateTimeOffset.UnixEpoch;
        List<Money> sent = [];
        List<DateTimeOffset> records = [];
        var sim = new PaymentSimulator(() => now, sent.Add, records.Add);
        now = now.AddSeconds(10);
        Assert.Equal(now, sim.Now);
        Assert.Empty(sent);
        sim.Submit(Sample.Amount);
        Assert.Equal(now, Assert.Single(records));
        void CoupledTick() { now = now.AddSeconds(10); sim.Submit(Sample.Amount); }
        CoupledTick();
        Assert.Equal(2, sent.Count);
    }
}
