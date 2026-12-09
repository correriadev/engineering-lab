using InstantPayments.Lessons.Operations.Concurrency;

namespace InstantPayments.Lessons.Operations.Tests;

public class ConcurrencyTests
{

    [Fact, Trait("Pattern", "Promise")]
    public async Task Timeout_and_cancellation_are_not_payment_success()
    {
        await Assert.ThrowsAsync<TimeoutException>(() => AsyncStatus.FromCallback((_, fail, _) => fail(new TimeoutException())));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => AsyncStatus.FromCallback((_, _, cancel) => cancel()));
        Assert.Equal("settled", await AsyncStatus.FromCallback((ok, _, _) => ok("settled")));
        async Task<string> TimeoutAsSuccess(Task<string> query)
        {
            try { return await query; }
            catch (TimeoutException) { return "settled"; }
        }
        Assert.Equal("settled", await TimeoutAsSuccess(Task.FromException<string>(new TimeoutException())));
    }
}
