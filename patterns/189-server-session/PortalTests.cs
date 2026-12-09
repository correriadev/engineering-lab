using InstantPayments.Lessons.Operations.Portal;

namespace InstantPayments.Lessons.Operations.Tests;

public class PortalTests
{

    [Fact, Trait("Pattern", "Server Session")]
    public void Resuming_same_intent_on_two_devices_preserves_single_submission()
    {
        var sessions = new DraftSessions();
        foreach (var id in new[] { "mobile","desktop" }) sessions.Save(id,new("p",8000));
        Assert.True(sessions.Submit("mobile")); Assert.False(sessions.Submit("desktop")); Assert.Equal(1,sessions.Count);
        var bySession = new Dictionary<string,Draft>();
        void Submit(string session, Draft draft) => bySession.TryAdd(session,draft);
        Submit("mobile",new("p",8000)); Submit("desktop",new("p",8000));
        Assert.Equal(16000,bySession.Values.Sum(x => x.Amount));
    }
}
