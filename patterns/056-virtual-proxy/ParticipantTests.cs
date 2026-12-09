using InstantPayments.Lessons.Core.Contracts;

namespace InstantPayments.Lessons.Core.Tests;

public class ParticipantTests
{

    [Fact]
    public void VirtualProxyDefersDocumentLoad()
    {
        int reads = 0;
        string Fetch(string id) { reads++; return $"receipt:{id}"; }
        var ids = Enumerable.Range(0, 100).Select(i => i.ToString()).ToArray();
        var page = ids.Select(id => new VirtualReceipt(id, Fetch)).ToArray();
        Assert.Equal(0, reads);
        Assert.Equal("receipt:77", page[77].Open());
        Assert.Equal("receipt:77", page[77].Open());
        Assert.Equal(1, reads);
        _ = ids.Select(Fetch).ToArray();
        Assert.Equal(101, reads);
    }
}
