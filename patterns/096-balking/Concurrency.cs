using System.Collections.Concurrent;

namespace InstantPayments.Lessons.Operations.Concurrency;

public sealed class BatchAdmissions
{
    private readonly ConcurrentDictionary<string, byte> running = new();
    public bool Start(string id) => running.TryAdd(id, 0);
    public void Finish(string id) => running.TryRemove(id, out _);
}
