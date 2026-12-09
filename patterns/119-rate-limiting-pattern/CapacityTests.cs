using InstantPayments.Lessons.Operations.Capacity;
using Xunit.Abstractions;

namespace InstantPayments.Lessons.Operations.Tests;

public class CapacityTests(ITestOutputHelper output)
{

    [Fact, Trait("Pattern", "Rate Limiting")]
    public async Task Clients_have_independent_windows()
    {
        var limiter = new PerClientWindow(1, 10);
        Assert.True(limiter.Allow("A", 0)); Assert.False(limiter.Allow("A", 9));
        Assert.True(limiter.Allow("B", 9)); Assert.True(limiter.Allow("A", 10));
        var global = new PerClientWindow(1, 10);
        Assert.True(global.Allow("*", 0)); Assert.False(global.Allow("*", 9));

        var concurrent = new PerClientWindow(1, 10);
        using var start = new Barrier(16);
        var attempts = Enumerable.Range(0, 16).Select(_ => Task.Factory.StartNew(() =>
        {
            start.SignalAndWait();
            return concurrent.Allow("A", 0);
        }, CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default)).ToArray();
        Assert.Single(await Task.WhenAll(attempts).WaitAsync(TimeSpan.FromSeconds(10)), accepted => accepted);
    }
}
