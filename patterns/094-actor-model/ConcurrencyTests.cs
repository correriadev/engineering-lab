using InstantPayments.Lessons.Operations.Concurrency;

namespace InstantPayments.Lessons.Operations.Tests;

public class ConcurrencyTests
{

    [Fact, Trait("Pattern", "Actor Model")]
    public async Task Restart_rebuilds_account_from_committed_messages()
    {
        string data = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        try {
            var actor = new JournalAccount(data, 10000);
            await using (var mailbox = new AccountMailbox())
                await mailbox.Post(() => { actor.Reserve(8000); return ValueTask.CompletedTask; });
            Assert.Equal(2000, new JournalAccount(data, 10000).Available);
            var volatileOnly = new LockedAccount(10000); Assert.True(volatileOnly.Reserve(8000));
            volatileOnly = new LockedAccount(10000); Assert.True(volatileOnly.Reserve(8000));
        } finally { File.Delete(data); }
    }
}
