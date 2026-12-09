using InstantPayments.Lessons.Core.Contracts;

namespace InstantPayments.Lessons.Core.Tests;

public class ParticipantTests
{

    [Fact]
    public void ProxyPartitionsCacheByDocumentAndOwner()
    {
        int reads = 0;
        var cache = new ReceiptProxy(id => { reads++; return $"receipt:{id}"; });
        Assert.Equal(cache.Get("A", "P1", "A"), cache.Get("A", "P1", "A"));
        Assert.Equal(1, reads);
        Assert.Throws<UnauthorizedAccessException>(() => cache.Get("A", "P1", "B"));
        Assert.Equal("receipt:P2", cache.Get("B", "P2", "B"));
        string? shared = null;
        string GlobalCache(string id) => shared ??= $"receipt:{id}";
        Assert.Equal(GlobalCache("P1"), GlobalCache("P2"));
    }
}
