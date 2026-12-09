using System.Collections.Concurrent;

namespace InstantPayments.Lessons.Operations.Concurrency;

// The dispatch lock protects acceptance of the work, not the work itself.
public sealed class LeaderFollowers
{
    private readonly SemaphoreSlim leadership = new(1);
    private readonly ConcurrentQueue<Func<Task>> jobs = new();
    public void Offer(Func<Task> job) => jobs.Enqueue(job);
    public async Task<bool> ServeNext()
    {
        Func<Task>? job;
        await leadership.WaitAsync();
        try { jobs.TryDequeue(out job); }
        finally { leadership.Release(); }
        if (job == null) return false;
        await job();
        return true;
    }
}
