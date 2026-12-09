using InstantPayments.Lessons.Operations.Concurrency;

namespace InstantPayments.Lessons.Operations.Tests;

public class ConcurrencyTests
{
    private static TaskCompletionSource Signal() => new(TaskCreationOptions.RunContinuationsAsynchronously);

    [Fact, Trait("Pattern", "Active Object")]
    public async Task Blocked_command_preserves_mailbox_order_while_bypass_reorders_effects()
    {
        var release = Signal();
        var effects = new List<string>();
        var mailbox = new AccountMailbox();
        await mailbox.Post(async () => { await release.Task; effects.Add("reserve"); });
        await mailbox.Post(() => { effects.Add("release"); return ValueTask.CompletedTask; });
        effects.Add("bypass"); release.SetResult(); await mailbox.DisposeAsync();
        Assert.Equal(new[] { "bypass", "reserve", "release" }, effects);
    }
}
