using InstantPayments.Lessons.Operations.Portal;

namespace InstantPayments.Lessons.Operations.Tests;

public class PortalTests
{

    [Fact, Trait("Pattern", "Front Controller")]
    public void Unmapped_routes_are_explicit_and_domain_rules_are_delegated()
    {
        var routes = new Routes(); int queries = 0;
        routes.Register("/instant-payments",id => { queries++; return id; });
        Assert.Equal((404,"not-found"),routes.Dispatch("/other","p"));
        Assert.Equal((200,"p"),routes.Dispatch("/instant-payments","p")); Assert.Equal(1,queries);
        string CatchAll(string path) => path == "/refund" ? "refunded" : "ok";
        Assert.Equal("ok",CatchAll("/other"));
    }
}
