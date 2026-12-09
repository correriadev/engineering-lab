using InstantPayments.Lessons.Operations.Capacity;
using Xunit.Abstractions;

namespace InstantPayments.Lessons.Operations.Tests;

public class CapacityTests(ITestOutputHelper output)
{

    [Fact, Trait("Pattern", "Circuit Breaker")]
    public void Open_circuit_suppresses_traffic_and_probes_after_cooldown()
    {
        long clock = 0;
        int calls = 0;
        string Fail() { calls++; throw new IOException(); }
        var circuit = new PartnerCircuit(() => clock, 5);
        Assert.Throws<IOException>(() => circuit.Query(Fail));
        Assert.Throws<InvalidOperationException>(() => circuit.Query(Fail));
        Assert.Equal(1, calls);
        Assert.Throws<IOException>(() => Fail());
        Assert.Equal(2, calls);
        clock += 5;
        Assert.Equal("settled", circuit.Query(() => "settled"));
        Assert.Equal("ok", circuit.Query(() => "ok"));
    }
}
