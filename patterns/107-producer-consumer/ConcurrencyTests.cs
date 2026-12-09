using System.Threading.Channels;

namespace InstantPayments.Lessons.Operations.Tests;

public class ConcurrencyTests
{

    [Fact, Trait("Pattern", "Producer-Consumer")]
    public async Task Producer_must_wait_for_consumer_capacity()
    {
        var pipe = Channel.CreateBounded<int>(1);
        Assert.True(pipe.Writer.TryWrite(7)); Assert.False(pipe.Writer.TryWrite(8));
        Assert.Equal(7, await pipe.Reader.ReadAsync()); Assert.True(pipe.Writer.TryWrite(8));
        var uncheckedPipe = Channel.CreateUnbounded<int>();
        Assert.True(uncheckedPipe.Writer.TryWrite(7)); Assert.True(uncheckedPipe.Writer.TryWrite(8));
    }
}
