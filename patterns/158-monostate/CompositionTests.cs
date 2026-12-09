using InstantPayments.Lessons.Operations.Composition;

namespace InstantPayments.Lessons.Operations.Tests;

public class CompositionTests
{

    [Fact, Trait("Pattern", "Monostate")]
    public void Two_objects_with_static_fields_leak_configuration()
    {
        var a = new ParticipantOptions { Address = "A" }; var b = new ParticipantOptions { Address = "B" };
        Assert.NotEqual(a.Address, b.Address);
        var first = new SharedOptions { Address = "A" }; var second = new SharedOptions { Address = "B" };
        Assert.Equal(second.Address, first.Address);
    }
}
