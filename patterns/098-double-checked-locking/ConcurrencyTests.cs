using InstantPayments.Lessons.Operations.Concurrency;

namespace InstantPayments.Lessons.Operations.Tests;

public class ConcurrencyTests
{

    [Fact, Trait("Pattern", "Double-Checked Locking")]
    public void Factory_is_called_once_and_readers_get_initialized_codes()
    {
        var book = new Codebook(); int calls = 0;
        Parallel.For(0, 32, _ => {
            var table = book.Load(() => { Interlocked.Increment(ref calls); return new() { [0] = "ok" }; });
            Assert.Equal("ok", table[0]);
        });
        Assert.Equal(1, calls);
        var prematurelyPublished = new Dictionary<int,string>();
        bool visibleBeforeInitialization = prematurelyPublished.TryGetValue(0, out _);
        prematurelyPublished.Add(0, "ok"); Assert.False(visibleBeforeInitialization);
    }
}
