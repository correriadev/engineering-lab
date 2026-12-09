using InstantPayments.Lessons.Operations.Capacity;
using Xunit.Abstractions;

namespace InstantPayments.Lessons.Operations.Tests;

public class CapacityTests(ITestOutputHelper output)
{

    [Fact, Trait("Pattern", "Throttling")]
    public void Export_pacing_keeps_interactive_work_available_between_ticks()
    {
        var sequence = new List<string>(); var pacer = new ExportPacer(1);
        foreach (var e in new[] { "e1", "e2" }) pacer.Submit(() => sequence.Add(e));
        pacer.Tick(); sequence.Add("payment-query"); pacer.Tick();
        Assert.Equal(new[] { "e1", "payment-query", "e2" }, sequence);
        sequence.Clear();
        foreach (var e in new[] { "e1", "e2" }) sequence.Add(e);
        sequence.Add("payment-query");
        Assert.Equal(2, sequence.IndexOf("payment-query"));
    }
}
