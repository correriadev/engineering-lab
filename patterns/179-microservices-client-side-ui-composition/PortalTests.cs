using InstantPayments.Lessons.Operations.Portal;

namespace InstantPayments.Lessons.Operations.Tests;

public class PortalTests
{
    private static string Offline() => throw new IOException();

    [Fact, Trait("Pattern", "Microservices Client-Side UI Composition")]
    public void Independent_portal_modules_mount_when_neighbour_is_unavailable()
    {
        var rendered = new List<string>();
        foreach (var module in Sections.Compose(("support",Offline),("statement",() => "p1"))) {
            if (module.Value != null) rendered.Add(module.Value);
        }
        Assert.Equal(new[] { "p1" },rendered); rendered.Clear();
        Assert.Throws<IOException>(() => { Offline(); rendered.Add("p1"); }); Assert.Empty(rendered);
    }
}
