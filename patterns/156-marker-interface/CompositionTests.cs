using InstantPayments.Lessons.Operations.Composition;

namespace InstantPayments.Lessons.Operations.Tests;

public class CompositionTests
{

    [Fact, Trait("Pattern", "Marker Interface")]
    public void New_marked_message_still_requires_effect_deduplication()
    {
        var message = new Confirm(Guid.NewGuid()); var consumer = new Consumer(); int markOnly = 0;
        foreach (IRedrivable delivery in new[] { message, message }) {
            consumer.Receive(delivery);
            markOnly++; // Eligibility shortcut: execute every marked delivery.
        }
        Assert.Equal(1, consumer.Applied); Assert.Equal(2, markOnly);
    }
}
