using InstantPayments.Lessons.Operations.Concurrency;

namespace InstantPayments.Lessons.Operations.Tests;

public class ConcurrencyTests
{

    [Fact, Trait("Pattern", "Lockable Object")]
    public void Per_instance_lock_cannot_protect_two_independent_hosts()
    {
        var account = new LockedAccount(10000); int accepted = 0;
        Parallel.For(0, 2, _ => { if (account.Reserve(8000)) Interlocked.Increment(ref accepted); });
        Assert.Equal(1, accepted);
        var replica = new LockedAccount(10000); Assert.True(replica.Reserve(8000));
    }
}
