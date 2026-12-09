using InstantPayments.Lessons.Operations.Portal;

namespace InstantPayments.Lessons.Operations.Tests;

public class PortalTests
{
    private static readonly PaymentView Pending = new("p1","accepted",8000,1);
    private static readonly PaymentView Settled = Pending with { Status = "settled",Version = 2 };

    [Fact, Trait("Pattern", "Flux")]
    public void Logged_actions_replay_the_same_state_after_late_arrival()
    {
        var store = new ActionStore(); store.Dispatch(Settled); store.Dispatch(Pending);
        var replay = new ActionStore(); foreach (var action in store.Actions) replay.Dispatch(action);
        Assert.Equal(Settled,replay.Current); Assert.Equal(store.Current,replay.Current);
        var privateComponentState = store.Actions.Last(); Assert.NotEqual(store.Current,privateComponentState);
    }
}
