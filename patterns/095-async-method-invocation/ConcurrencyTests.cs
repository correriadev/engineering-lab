using InstantPayments.Lessons.Operations.Concurrency;

namespace InstantPayments.Lessons.Operations.Tests;

public class ConcurrencyTests
{

    [Fact, Trait("Pattern", "Async Method Invocation")]
    public async Task Caller_observes_the_operation_that_fails_later()
    {
        var response = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
        var direct = AsyncStatus.Query(_ => response.Task, default);
        Task Discard() { _ = AsyncStatus.Query(_ => response.Task, default); return Task.CompletedTask; }
        Assert.True(Discard().IsCompletedSuccessfully); Assert.False(direct.IsCompleted);
        response.SetException(new IOException());
        await Assert.ThrowsAsync<IOException>(() => direct);
    }
}
