using System.Threading.Channels;

namespace InstantPayments.Lessons.Operations.Capacity;

public sealed class ReceiptBacklog(int capacity)
{
    private readonly Channel<int> queue = Channel.CreateBounded<int>(capacity);
    public ValueTask AddAsync(int id, CancellationToken cancel = default) => queue.Writer.WriteAsync(id, cancel);
    public ValueTask<int> TakeAsync(CancellationToken cancel = default) => queue.Reader.ReadAsync(cancel);
    public bool TryAdmit(int id) => queue.Writer.TryWrite(id);
}
