using InstantPayments.Lessons.Operations.Composition;

namespace InstantPayments.Lessons.Operations.Tests;

public class CompositionTests
{

    [Fact, Trait("Pattern", "Multiton")]
    public void Clients_are_reused_per_participant_and_old_keys_evicted()
    {
        var clients = new PartnerClients(5); var first = clients.Get("a", 0);
        Assert.Same(first, clients.Get("a", 4)); Assert.NotSame(first, clients.Get("a", 5));
        for (int i = 6; i < 50; i++) clients.Get(i.ToString(), i);
        Assert.Equal(5, clients.Count);
        var eternal = Enumerable.Range(6,44).ToDictionary(i => i, i => new PartnerClients.Client(i.ToString()));
        Assert.Equal(44, eternal.Count);
    }
}
