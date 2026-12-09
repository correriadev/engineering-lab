using System.Collections.Concurrent;

namespace Pix.Lessons.Operations.Concurrency;

public sealed class BatchAdmissions
{
    private readonly ConcurrentDictionary<string, byte> running = new();
    public bool Start(string id) => running.TryAdd(id, 0);
    public void Finish(string id) => running.TryRemove(id, out _);
}
