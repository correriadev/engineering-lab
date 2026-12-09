using InstantPayments.Lessons.Core.Policies;

namespace InstantPayments.Lessons.Core.Tests;

public class PolicyTests
{

    [Fact]
    public void MonadPreservesFirstFailureAndSkipsTheDebit()
    {
        var calls = 0;
        Result<string> Debit(string id) { calls++; return Result<string>.Ok(id); }
        var failed = Result<string>.Fail("unresolved destination");
        Assert.Equal("unresolved destination", failed.Bind(Debit).Error);
        Assert.Equal(0, calls);
        var directory = new Dictionary<string, string>();
        var credited = new List<string>();
        string LegacyResolve(string key) => directory.GetValueOrDefault(key, "default-account");
        credited.Add(LegacyResolve("absent-key"));
        Assert.Equal("default-account", Assert.Single(credited));
    }
}
