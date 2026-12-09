using InstantPayments.Lessons.Operations.Topology;

namespace InstantPayments.Lessons.Operations.Tests;

public class TopologyTests
{

    [Fact, Trait("Pattern", "Registry")]
    public void Adapter_collision_and_missing_key_are_observable()
    {
        var adapters = new Adapters<string>(); adapters.Register("psp", "a");
        Assert.Throws<ArgumentException>(() => adapters.Register("psp", "b"));
        Assert.Throws<KeyNotFoundException>(() => adapters.Resolve("typo"));
        Assert.Equal("a", adapters.Resolve("psp"));
        var overwrite = new Dictionary<string, string> { ["psp"] = "a" }; overwrite["psp"] = "b";
        Assert.NotEqual(adapters.Resolve("psp"), overwrite["psp"]);
    }
}
