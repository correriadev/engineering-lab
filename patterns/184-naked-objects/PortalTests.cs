using InstantPayments.Lessons.Operations.Portal;

namespace InstantPayments.Lessons.Operations.Tests;

public class PortalTests
{
    private sealed class AdminModel
    {
        public long Balance { get; set; }
        [OperatorAction] public void Refresh() { }
    }

    [Fact, Trait("Pattern", "Naked Objects")]
    public void Only_explicit_operator_actions_appear_on_administrative_screen()
    {
        var record = new AdminModel();
        Assert.Equal(new[] { "Refresh" },OperatorActions.For(record));
        var raw = record.GetType().GetMethods().Select(m => m.Name);
        Assert.Contains("set_Balance",raw);
    }
}
