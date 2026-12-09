using InstantPayments.Lessons.Operations.Composition;

namespace InstantPayments.Lessons.Operations.Tests;

public class CompositionTests
{
    private sealed class Resource : IDisposable, IAsyncDisposable
    {
        public bool Released { get; private set; }
        public void Dispose() => Released = true;
        public ValueTask DisposeAsync() { Dispose(); return ValueTask.CompletedTask; }
    }

    [Fact, Trait("Pattern", "Resource Acquisition Is Initialization (RAII)")]
    public async Task Cancellation_disposes_the_owned_stream()
    {
        var lease = new Resource(); using var stop = new CancellationTokenSource(); stop.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            ResourceScope.Read(() => lease, token => Task.FromCanceled(token), stop.Token));
        Assert.True(lease.Released);
        var manual = new Resource();
        async Task Abandon() { await Task.FromCanceled(stop.Token); manual.Dispose(); }
        await Assert.ThrowsAnyAsync<OperationCanceledException>(Abandon); Assert.False(manual.Released);
    }
}
