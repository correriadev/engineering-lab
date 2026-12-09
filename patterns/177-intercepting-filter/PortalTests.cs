using InstantPayments.Lessons.Operations.Portal;

namespace InstantPayments.Lessons.Operations.Tests;

public class PortalTests
{

    [Fact, Trait("Pattern", "Intercepting Filter")]
    public void Log_receives_redacted_data_even_when_handler_fails()
    {
        var log = new List<string>(); Action<Request> fail = _ => throw new IOException();
        var req = new Request("c1","synthetic-key");
        var safe = PortalFilters.Mask(PortalFilters.Log(log.Add,fail));
        Assert.Throws<IOException>(() => safe(req)); Assert.Equal("c1/***",log.Single()); log.Clear();
        var unsafeOrder = PortalFilters.Log(log.Add,PortalFilters.Mask(fail));
        Assert.Throws<IOException>(() => unsafeOrder(req)); Assert.Contains("synthetic-key",log.Single());
    }
}
