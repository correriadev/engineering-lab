using InstantPayments.Lessons.Operations.Portal;

namespace InstantPayments.Lessons.Operations.Tests;

public class PortalTests
{
    private static readonly PaymentView Pending = new("p1","accepted",8000,1);
    private static readonly PaymentView Settled = Pending with { Status = "settled",Version = 2 };
    private sealed class View : IReconciliationView
    {
        public List<string> Seen { get; } = []; public void Show(string text) => Seen.Add(text);
    }

    [Fact, Trait("Pattern", "Model-View-Presenter (MVP)")]
    public void Presenter_handles_missing_data_without_a_browser()
    {
        var view = new View(); var presenter = new ReconciliationPresenter(view);
        presenter.Present(null); presenter.Present(Settled);
        Assert.Equal(new[] { "no data","settled" },view.Seen);
        void DomOnly(IPageDriver? browser) => (browser ?? throw new InvalidOperationException("browser")).Read("#status");
        Assert.Throws<InvalidOperationException>(() => DomOnly(null));
    }
}
