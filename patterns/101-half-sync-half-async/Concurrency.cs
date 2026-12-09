namespace InstantPayments.Lessons.Operations.Concurrency;
public sealed class BoundedExecutor(int slots)
{
    private readonly SemaphoreSlim available = new(slots);
    public async Task Run(Func<Task> action)
    {
        await available.WaitAsync();
        try { await action(); }
        finally { available.Release(); }
    }
}
