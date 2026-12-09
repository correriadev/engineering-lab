using Pix.Lessons.Core.Initiation;

namespace Pix.Lessons.Core.Tests;

public class InitiationTests
{

    [Fact]
    public void RoleObjectPreservesParticipantIdentity()
    {
        var bank = new Participant("PSP1");
        Assert.Same(bank.AsPayer().Participant, bank.AsReceiver().Participant);
        var secondRegistration = new Participant(Guid.NewGuid().ToString());
        Assert.NotEqual(bank.Id, secondRegistration.AsReceiver().Participant.Id);
    }
}
