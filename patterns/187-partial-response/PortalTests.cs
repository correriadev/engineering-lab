using InstantPayments.Lessons.Operations.Portal;

namespace InstantPayments.Lessons.Operations.Tests;

public class PortalTests
{
    private static readonly PaymentView Pending = new("p1","accepted",8000,1);

    [Fact, Trait("Pattern", "Partial Response")]
    public void Unrequested_document_is_never_loaded_and_identity_is_mandatory()
    {
        int reads = 0; string Load() { reads++; return "doc"; }
        var result = PartialReceipt.Project(Pending,new HashSet<string>{"status"},Load);
        Assert.Equal(0,reads); Assert.Equal("p1",result["id"]);
        var overfetch = new Dictionary<string,string>{{"id",Pending.Id},{"document",Load()}};
        overfetch.Remove("document"); Assert.Equal(1,reads);
    }
}
