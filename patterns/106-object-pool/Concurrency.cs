using System.Collections.Concurrent;

namespace InstantPayments.Lessons.Operations.Concurrency;
public sealed class ExportBuffers
{
    private readonly ConcurrentBag<byte[]> pool = new();
    public byte[] Rent() => pool.TryTake(out var buffer) ? buffer : new byte[256];
    public void Return(byte[] buffer) { Array.Clear(buffer); pool.Add(buffer); }
}
