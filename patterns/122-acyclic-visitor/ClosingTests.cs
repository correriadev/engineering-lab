using InstantPayments.Lessons.Operations.Closing;

namespace InstantPayments.Lessons.Operations.Tests;

public class ClosingTests
{
    private static Movement[] Example() =>
        [new Credit(1, "A", 8000), new Credit(2, "A", 8000), new Refund(3, "A", 2000), new Credit(1, "A", 8000)];

    private sealed class RefundAudit : IAudit<Refund>
    {
        public List<int> Audited { get; } = [];
        public void Inspect(Refund m) => Audited.Add(m.Id);
    }

    [Fact, Trait("Pattern", "Acyclic Visitor")]
    public void Refund_audit_only_accepts_its_optional_movement_interface()
    {
        var audit = new RefundAudit();
        Assert.False(Example()[0].TryAudit(audit));
        Assert.True(Example()[2].TryAudit(audit));
        Assert.Equal(new[] { 3 }, audit.Audited);
        Assert.False(typeof(IMovementVisitor).IsAssignableFrom(typeof(RefundAudit)));
        Assert.Contains(typeof(IMovementVisitor).GetMethods(), m => m.GetParameters()[0].ParameterType == typeof(Credit));
    }
}
