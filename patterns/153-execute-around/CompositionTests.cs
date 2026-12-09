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

    [Fact, Trait("Pattern", "Execute Around")]
    public void Scope_releases_reader_on_parse_error()
    {
        var resource = new Resource();
        Assert.Throws<FormatException>(() => ResourceScope.With<int>(() => resource, () => int.Parse("broken")));
        Assert.True(resource.Released);
        var manual = new Resource();
        Assert.Throws<FormatException>(() => { _ = int.Parse("broken"); manual.Dispose(); });
        Assert.False(manual.Released);
    }
}
