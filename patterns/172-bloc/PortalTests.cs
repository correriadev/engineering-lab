using InstantPayments.Lessons.Operations.Portal;

namespace InstantPayments.Lessons.Operations.Tests;

public class PortalTests
{

    [Fact, Trait("Pattern", "Bloc")]
    public void Double_click_keeps_intent_until_confirmation()
    {
        var bloc = new SubmitBloc(Guid.NewGuid); var first = bloc.Submit();
        Assert.Equal(first,bloc.Submit()); bloc.Finish(first); Assert.NotEqual(first,bloc.Submit());
        Func<Guid> uncheckedHandler = Guid.NewGuid; Assert.NotEqual(uncheckedHandler(),uncheckedHandler());
    }
}
