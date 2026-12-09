using InstantPayments.Lessons.Operations.Portal;

namespace InstantPayments.Lessons.Operations.Tests;

public class PortalTests
{
    private sealed class Driver(string button,string result) : IPageDriver
    {
        private bool submitted;
        public void Click(string selector) { if (selector != button) throw new KeyNotFoundException(); submitted = true; }
        public string Read(string selector) => selector == result && submitted ? "accepted" : throw new KeyNotFoundException();
    }

    [Fact, Trait("Pattern", "Page Object")]
    public void Semantic_submit_and_read_work_after_selector_rename()
    {
        foreach (var selectors in new[] { ("#send","#status"), ("#confirm","#receipt-status") }) {
            var screen = new ReceiptPageObject(new Driver(selectors.Item1,selectors.Item2),selectors.Item1,selectors.Item2);
            screen.Submit(); Assert.Equal("accepted",screen.Status());
        }
        var mismatched = new ReceiptPageObject(new Driver("#new","#state"),"#old","#state");
        Assert.Throws<KeyNotFoundException>(mismatched.Submit);
        // A helper that swallows driver failures reports success even with a stale selector.
        bool SwallowsDriverFailure()
        {
            try { mismatched.Submit(); } catch (KeyNotFoundException) { }
            return true;
        }
        Assert.True(SwallowsDriverFailure());
        Assert.Throws<KeyNotFoundException>(() => mismatched.Status());
    }
}
