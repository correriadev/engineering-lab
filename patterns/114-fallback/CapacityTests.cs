using InstantPayments.Lessons.Operations.Capacity;
using Xunit.Abstractions;

namespace InstantPayments.Lessons.Operations.Tests;

public class CapacityTests(ITestOutputHelper output)
{

    [Fact, Trait("Pattern", "Fallback")]
    public void Fallback_exposes_age_and_source_instead_of_assuming_success()
    {
        Observation Offline() => throw new IOException();
        var last = new Observation("pending", 4, "partner");
        var observation = PartnerQueries.WithFallback(Offline, last);
        Assert.Equal(new Observation("pending", 4, "cache"), observation);
        Observation unsafeDefault;
        try { unsafeDefault = Offline(); }
        catch (IOException) { unsafeDefault = new("settled", 9, "default"); }
        Assert.NotEqual(last.Status, unsafeDefault.Status);
    }
}
