using InstantPayments.Lessons.Operations.Concurrency;

namespace InstantPayments.Lessons.Operations.Tests;

public class ConcurrencyTests
{
    private static TaskCompletionSource Signal() => new(TaskCreationOptions.RunContinuationsAsynchronously);

    [Fact, Trait("Pattern", "Reactor")]
    public async Task Dispatching_a_slow_connection_does_not_hold_up_a_ready_connection()
    {
        var read = Signal(); int seen = 0;
        Func<Task>[] callbacks = [() => read.Task, () => { seen++; return Task.CompletedTask; }];
        var all = Reactor.Dispatch(callbacks); Assert.Equal(1, seen); read.SetResult(); await all;
        read = Signal(); seen = 0;
        async Task Serial() { foreach (var callback in callbacks) await callback(); }
        var serial = Serial(); Assert.Equal(0, seen); read.SetResult(); await serial;
    }
}
