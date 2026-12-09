using InstantPayments.Lessons.Core.Initiation;

namespace InstantPayments.Lessons.Core.Tests;

public class InitiationTests
{

    [Fact]
    public void ValueObjectNormalizesAccountIdentity()
    {
        Assert.Single(new HashSet<AccountRef> { new(" account-a "), new("ACCOUNT-A") });
        Assert.Equal(2, new HashSet<ReferenceAccount> { new("ACCOUNT-A"), new("ACCOUNT-A") }.Count);
    }
    private sealed class ReferenceAccount(string id) { public string Id { get; } = id; }
}
