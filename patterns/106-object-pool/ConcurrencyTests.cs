using InstantPayments.Lessons.Operations.Concurrency;

namespace InstantPayments.Lessons.Operations.Tests;

public class ConcurrencyTests
{

    [Fact, Trait("Pattern", "Object Pool")]
    public void Next_export_cannot_read_previous_receipt_bytes()
    {
        var pool = new ExportBuffers(); var owned = pool.Rent(); owned[0] = 42; pool.Return(owned);
        var next = pool.Rent(); Assert.Same(owned, next); Assert.Equal(0, next[0]);
        var unsafePool = new Stack<byte[]>(); next[0] = 42; unsafePool.Push(next);
        Assert.Equal(42, unsafePool.Pop()[0]);
    }
}
