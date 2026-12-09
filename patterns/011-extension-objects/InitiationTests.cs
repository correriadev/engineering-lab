using InstantPayments.Lessons.Core.Initiation;

namespace InstantPayments.Lessons.Core.Tests;

public class InitiationTests
{

    private sealed class Lookup : IReceiptLookup { public string Get(string id) => $"receipt:{id}"; }
    private sealed class UnsupportedLookup : IReceiptLookup { public string Get(string id) => throw new NotSupportedException(); }
    [Fact]
    public void ExtensionObjectsAdvertiseOptionalLookup()
    {
        var simple = new Extensions();
        var extended = new Extensions();
        extended.Register<IReceiptLookup>(new Lookup());
        Assert.Null(simple.Find<IReceiptLookup>());
        Assert.Equal("receipt:P1", extended.Find<IReceiptLookup>()!.Get("P1"));
        Assert.Throws<NotSupportedException>(() => new UnsupportedLookup().Get("P1"));
    }
}
