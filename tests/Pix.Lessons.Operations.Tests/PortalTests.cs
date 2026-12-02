using System.Globalization;
using System.Text.Json;
using Pix.Lessons.Operations.Portal;
using Xunit;

namespace Pix.Lessons.Operations.Tests;

public class PortalTests
{
    private static readonly PaymentView Pending = new("p1","aceito",8000,1);
    private static readonly PaymentView Settled = Pending with { Status = "liquidado",Version = 2 };
    private static string Offline() => throw new IOException();
    private sealed class View : IReconciliationView
    {
        public List<string> Seen { get; } = []; public void Show(string text) => Seen.Add(text);
    }
    private sealed class AdminModel
    {
        public long Balance { get; set; }
        [OperatorAction] public void Refresh() { }
    }
    private sealed class Driver(string button,string result) : IPageDriver
    {
        private bool submitted;
        public void Click(string selector) { if (selector != button) throw new KeyNotFoundException(); submitted = true; }
        public string Read(string selector) => selector == result && submitted ? "aceito" : throw new KeyNotFoundException();
    }

    [Fact, Trait("Pattern", "Backends For Frontends")]
    public void Payer_and_operator_share_the_same_authoritative_payment_status()
    {
        Assert.Equal(PixBffs.Payer(Pending).Status,PixBffs.Operations(Pending).Status);
        Assert.Equal(1,PixBffs.Operations(Pending).Revision);
        var recomputed = Pending.Cents > 0 ? "liquidado" : "rejeitado";
        Assert.NotEqual(PixBffs.Payer(Pending).Status,recomputed);
    }

    [Fact, Trait("Pattern", "Bloc")]
    public void Double_click_keeps_intent_until_confirmation()
    {
        var bloc = new SubmitBloc(Guid.NewGuid); var first = bloc.Submit();
        Assert.Equal(first,bloc.Submit()); bloc.Finish(first); Assert.NotEqual(first,bloc.Submit());
        Func<Guid> uncheckedHandler = Guid.NewGuid; Assert.NotEqual(uncheckedHandler(),uncheckedHandler());
    }

    [Fact, Trait("Pattern", "Client Session")]
    public void Browser_draft_must_be_revalidated_against_server_balance()
    {
        string cached = JsonSerializer.Serialize(new Draft("p",8000));
        Assert.Throws<InvalidOperationException>(() => BrowserDrafts.Restore(cached,2000));
        Assert.Equal(8000,BrowserDrafts.Restore(cached,10000).Amount);
        var trustedClaim = JsonSerializer.Deserialize<Draft>(cached)!; Assert.True(trustedClaim.Amount > 2000);
    }

    [Fact, Trait("Pattern", "Composite View")]
    public void Receipt_survives_timeline_failure_as_a_distinct_section()
    {
        var card = Sections.Compose(("recibo",() => Settled.Status),("linha do tempo",Offline));
        Assert.Equal("liquidado",card[0].Value); Assert.Null(card[1].Value);
        Assert.Throws<IOException>(() => string.Join('/', Settled.Status, Offline()));
    }

    [Fact, Trait("Pattern", "Flux")]
    public void Logged_actions_replay_the_same_state_after_late_arrival()
    {
        var store = new ActionStore(); store.Dispatch(Settled); store.Dispatch(Pending);
        var replay = new ActionStore(); foreach (var action in store.Actions) replay.Dispatch(action);
        Assert.Equal(Settled,replay.Current); Assert.Equal(store.Current,replay.Current);
        var privateComponentState = store.Actions.Last(); Assert.NotEqual(store.Current,privateComponentState);
    }

    [Fact, Trait("Pattern", "Front Controller")]
    public void Unmapped_routes_are_explicit_and_domain_rules_are_delegated()
    {
        var routes = new Routes(); int queries = 0;
        routes.Register("/pix",id => { queries++; return id; });
        Assert.Equal((404,"not-found"),routes.Dispatch("/other","p"));
        Assert.Equal((200,"p"),routes.Dispatch("/pix","p")); Assert.Equal(1,queries);
        string CatchAll(string path) => path == "/refund" ? "refunded" : "ok";
        Assert.Equal("ok",CatchAll("/other"));
    }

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

    [Fact, Trait("Pattern", "Microservices Aggregator")]
    public void Aggregating_a_failed_notice_does_not_reclassify_the_payment()
    {
        var bundle = Sections.Compose(("pagamento",() => Settled.Status),("aviso",Offline));
        Assert.Equal("liquidado",bundle.Single(s => s.Name == "pagamento").Value);
        Assert.Null(bundle.Single(s => s.Name == "aviso").Value);
        string unsafeState; try { Offline(); unsafeState = Settled.Status; } catch (IOException) { unsafeState = "rejeitado"; }
        Assert.NotEqual(Settled.Status,unsafeState);
    }

    [Fact, Trait("Pattern", "Microservices Client-Side UI Composition")]
    public void Independent_portal_modules_mount_when_neighbour_is_unavailable()
    {
        var rendered = new List<string>();
        foreach (var module in Sections.Compose(("suporte",Offline),("extrato",() => "p1"))) {
            if (module.Value != null) rendered.Add(module.Value);
        }
        Assert.Equal(new[] { "p1" },rendered); rendered.Clear();
        Assert.Throws<IOException>(() => { Offline(); rendered.Add("p1"); }); Assert.Empty(rendered);
    }

    [Fact, Trait("Pattern", "Model-View-Controller (MVC)")]
    public void Both_receipt_formats_preserve_controller_model_status()
    {
        var mvc = new ReceiptController(_ => Pending);
        Assert.Equal("p1/aceito",mvc.Render("p1",p => p.Id+"/"+p.Status));
        Assert.Equal("aceito",mvc.Render("p1",p => p.Status));
        Assert.Equal("liquidado",mvc.Render("p1",p => p.Cents > 0 ? "liquidado" : p.Status));
    }

    [Fact, Trait("Pattern", "Model-View-Intent (MVI)")]
    public void Older_reload_cannot_replace_newer_confirmation()
    {
        var page = new ReloadIntent(); int first = page.Request(); int second = page.Request();
        page.Received(second,Settled); page.Received(first,Pending);
        Assert.Equal(Settled,page.Current);
        var arrivals = new[] { Settled, Pending }; Assert.Equal(Pending,arrivals.Last());
    }

    [Fact, Trait("Pattern", "Model-View-Presenter (MVP)")]
    public void Presenter_handles_missing_data_without_a_browser()
    {
        var view = new View(); var presenter = new ReconciliationPresenter(view);
        presenter.Present(null); presenter.Present(Settled);
        Assert.Equal(new[] { "sem dados","liquidado" },view.Seen);
        void DomOnly(IPageDriver? browser) => (browser ?? throw new InvalidOperationException("browser")).Read("#status");
        Assert.Throws<InvalidOperationException>(() => DomOnly(null));
    }

    [Fact, Trait("Pattern", "Model-View-ViewModel")]
    public void Binding_updates_disabled_state_while_server_revalidates_amount()
    {
        var vm = new DraftViewModel(); var notifications = new List<string?>();
        vm.PropertyChanged += (_,args) => notifications.Add(args.PropertyName);
        vm.Apply("liquidado"); Assert.False(vm.CanSubmit); Assert.Equal("CanSubmit",notifications.Single());
        var forged = JsonSerializer.Serialize(new Draft("p",8000));
        Assert.Throws<InvalidOperationException>(() => BrowserDrafts.Restore(forged,2000));
        var accepted = new List<string>();
        void BrowserOnly(string draft,bool enabled) { if (enabled) accepted.Add(draft); }
        BrowserOnly(forged,true);
        Assert.Equal(forged,Assert.Single(accepted));
    }

    [Fact, Trait("Pattern", "Naked Objects")]
    public void Only_explicit_operator_actions_appear_on_administrative_screen()
    {
        var record = new AdminModel();
        Assert.Equal(new[] { "Refresh" },OperatorActions.For(record));
        var raw = record.GetType().GetMethods().Select(m => m.Name);
        Assert.Contains("set_Balance",raw);
    }

    [Fact, Trait("Pattern", "Page Controller")]
    public void Divergence_page_validates_identity_before_delegating()
    {
        var controller = new DivergencePage(id => $"audit/{id}");
        Assert.Throws<ArgumentException>(() => controller.Open(" ")); Assert.Equal("audit/p1",controller.Open("p1"));
        string CopiedRoute(string id) => "audit/" + id.Trim();
        Assert.Equal("audit/",CopiedRoute(" "));
    }

    [Fact, Trait("Pattern", "Page Object")]
    public void Semantic_submit_and_read_work_after_selector_rename()
    {
        foreach (var selectors in new[] { ("#send","#status"), ("#confirm","#receipt-status") }) {
            var screen = new ReceiptPageObject(new Driver(selectors.Item1,selectors.Item2),selectors.Item1,selectors.Item2);
            screen.Submit(); Assert.Equal("aceito",screen.Status());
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

    [Fact, Trait("Pattern", "Partial Response")]
    public void Unrequested_document_is_never_loaded_and_identity_is_mandatory()
    {
        int reads = 0; string Load() { reads++; return "doc"; }
        var result = PartialReceipt.Project(Pending,new HashSet<string>{"status"},Load);
        Assert.Equal(0,reads); Assert.Equal("p1",result["id"]);
        var overfetch = new Dictionary<string,string>{{"id",Pending.Id},{"document",Load()}};
        overfetch.Remove("document"); Assert.Equal(1,reads);
    }

    [Fact, Trait("Pattern", "Presentation Model")]
    public void Local_acceptance_and_confirmation_have_different_customer_text()
    {
        Assert.Equal(new TrackingText("Aguardando confirmação",5),TrackingText.From(Pending,5));
        Assert.Equal(new TrackingText("Pagamento confirmado",7),TrackingText.From(Settled,7));
        var unsafeText = !string.IsNullOrEmpty(Pending.Id) ? "Pagamento confirmado" : "";
        Assert.NotEqual(TrackingText.From(Pending,5).Label,unsafeText);
    }

    [Fact, Trait("Pattern", "Server Session")]
    public void Resuming_same_intent_on_two_devices_preserves_single_submission()
    {
        var sessions = new DraftSessions();
        foreach (var id in new[] { "mobile","desktop" }) sessions.Save(id,new("p",8000));
        Assert.True(sessions.Submit("mobile")); Assert.False(sessions.Submit("desktop")); Assert.Equal(1,sessions.Count);
        var bySession = new Dictionary<string,Draft>();
        void Submit(string session, Draft draft) => bySession.TryAdd(session,draft);
        Submit("mobile",new("p",8000)); Submit("desktop",new("p",8000));
        Assert.Equal(16000,bySession.Values.Sum(x => x.Amount));
    }

    [Fact, Trait("Pattern", "Service to Worker")]
    public void Rendering_again_cannot_reissue_payment()
    {
        int queries = 0, debits = 0;
        var pipeline = new PortalDispatcher(_ => { queries++; return Settled; },view => view.Status);
        Assert.Equal("liquidado",pipeline.Receipt("p")); Assert.Equal("liquidado",pipeline.Receipt("p")); Assert.Equal(2,queries);
        var sideEffectView = new PortalDispatcher(_ => Settled,v => { debits++; return v.Status; });
        sideEffectView.Receipt("p"); sideEffectView.Receipt("p"); Assert.Equal(2,debits);
    }

    [Fact, Trait("Pattern", "Session Facade")]
    public void Support_read_returns_a_detached_bundle_to_the_operator()
    {
        int reads = 0; var facade = new SupportFacade(_ => { reads++; return Settled; },_ => { reads++; return null; });
        var snapshot = facade.Open("p1"); Assert.Equal(2,reads); Assert.Equal("liquidado",snapshot.Payment.Status); Assert.Null(snapshot.Notice);
        using var sharedTransaction = new SemaphoreSlim(1);
        Assert.True(sharedTransaction.Wait(0)); Assert.False(sharedTransaction.Wait(0));
    }

    [Theory, InlineData(1L,"0,01"), InlineData(123456789L,"1.234.567,89"), Trait("Pattern", "Template View")]
    public void Receipt_template_handles_brazilian_cents_without_reading_rendered_money(long cents,string expected)
    {
        var view = Pending with { Cents = cents };
        Assert.Contains(expected,ReceiptFormat.Render(view));
        Assert.False(long.TryParse(ReceiptFormat.Money(cents),NumberStyles.Integer,CultureInfo.InvariantCulture,out _));
        Assert.Equal(cents,view.Cents);
    }

    [Fact, Trait("Pattern", "View Helper")]
    public void Formatting_changes_neither_instant_nor_financial_state()
    {
        var instant = new DateTimeOffset(2024,1,1,12,30,0,TimeSpan.Zero);
        Assert.Equal("09:30",ReceiptFormat.Time(instant,TimeSpan.FromHours(-3)));
        Assert.Contains("80,00",ReceiptFormat.Money(Pending.Cents)); Assert.Equal("aceito",Pending.Status);
        PaymentView Impure(PaymentView input) => input with { Status = "liquidado" };
        Assert.NotEqual(Pending.Status,Impure(Pending).Status);
    }
}
