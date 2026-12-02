using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Text.Json;

namespace Pix.Lessons.Operations.Portal;

public sealed record PaymentView(string Id, string Status, long Cents, int Version);
public sealed record CustomerCard(string Id, string Status);
public sealed record OperatorCard(string Id, string Status, int Revision);
public static class PixBffs
{
    public static CustomerCard Payer(PaymentView p) => new(p.Id, p.Status);
    public static OperatorCard Operations(PaymentView p) => new(p.Id, p.Status, p.Version);
}

public sealed class SubmitBloc(Func<Guid> nextId)
{
    public Guid? InFlight { get; private set; }
    public Guid Submit() => InFlight ??= nextId();
    public void Finish(Guid payment) { if (InFlight == payment) InFlight = null; }
}
public sealed record Draft(string PaymentId, long Amount);
public static class BrowserDrafts
{
    public static Draft Restore(string json, long authoritativeBalance)
    {
        var draft = JsonSerializer.Deserialize<Draft>(json) ?? throw new FormatException();
        if (draft.Amount <= 0 || draft.Amount > authoritativeBalance) throw new InvalidOperationException("saldo");
        return draft;
    }
}
public sealed record Section(string Name, string? Value);
public static class Sections
{
    public static Section Load(string name, Func<string> reader)
    {
        try { return new(name, reader()); } catch (IOException) { return new(name,null); }
    }
    public static Section[] Compose(params (string Name, Func<string> Read)[] modules) =>
        modules.Select(m => Load(m.Name, m.Read)).ToArray();
}

public sealed class ActionStore
{
    private readonly List<PaymentView> actions = [];
    public PaymentView? Current { get; private set; }
    public IReadOnlyList<PaymentView> Actions => actions.AsReadOnly();
    public void Dispatch(PaymentView action)
    {
        actions.Add(action);
        if (Current == null || action.Id == Current.Id && action.Version > Current.Version)
            Current = action;
    }
}

public sealed class Routes
{
    private readonly Dictionary<string, Func<string,string>> pages = new();
    public void Register(string path, Func<string,string> handler) => pages.Add(path,handler);
    public (int Code, string Body) Dispatch(string path, string id) =>
        pages.TryGetValue(path,out var handler) ? (200,handler(id)) : (404,"not-found");
}
public sealed record Request(string Correlation, string Recipient);
public static class PortalFilters
{
    public static Action<Request> Mask(Action<Request> next) => input => next(input with { Recipient = "***" });
    public static Action<Request> Log(Action<string> write, Action<Request> next) =>
        input => { write(input.Correlation + "/" + input.Recipient); next(input); };
}

public sealed class ReceiptController(Func<string, PaymentView> query)
{
    public string Render(string id, Func<PaymentView,string> view) => view(query(id));
}
public sealed class ReloadIntent
{
    private int latest;
    public PaymentView? Current { get; private set; }
    public int Request() => ++latest;
    public void Received(int request, PaymentView result) { if (request == latest) Current = result; }
}
public interface IReconciliationView { void Show(string text); }
public sealed class ReconciliationPresenter(IReconciliationView view)
{
    public void Present(PaymentView? value) => view.Show(value?.Status ?? "sem dados");
}
public sealed class DraftViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;
    public bool CanSubmit { get; private set; } = true;
    public void Apply(string status)
    {
        CanSubmit = status == "rascunho";
        PropertyChanged?.Invoke(this, new(nameof(CanSubmit)));
    }
}

[AttributeUsage(AttributeTargets.Method)] public sealed class OperatorActionAttribute : Attribute { }
public static class OperatorActions
{
    public static string[] For(object model) => model.GetType().GetMethods()
        .Where(m => m.IsDefined(typeof(OperatorActionAttribute))).Select(m => m.Name).ToArray();
}

public sealed class DivergencePage(Func<string, string> resolve)
{
    public string Open(string id) => string.IsNullOrWhiteSpace(id)
        ? throw new ArgumentException("id") : resolve(id);
}
public interface IPageDriver { string Read(string selector); void Click(string selector); }
public sealed class ReceiptPageObject(IPageDriver driver, string submitSelector, string statusSelector)
{
    public void Submit() => driver.Click(submitSelector);
    public string Status() => driver.Read(statusSelector);
}
public static class PartialReceipt
{
    public static Dictionary<string,string> Project(PaymentView payment, IReadOnlySet<string> fields, Func<string> document)
    {
        var view = new Dictionary<string,string> { ["id"] = payment.Id };
        if (fields.Contains("status")) view.Add("status", payment.Status);
        if (fields.Contains("document")) view.Add("document", document());
        return view;
    }
}

public sealed record TrackingText(string Label, long AsOf)
{
    public static TrackingText From(PaymentView p, long asOf) =>
        new(p.Status switch { "liquidado" => "Pagamento confirmado", "rejeitado" => "Pagamento recusado",
            _ => "Aguardando confirmação" }, asOf);
}
public sealed class DraftSessions
{
    private readonly Dictionary<string, Draft> drafts = [];
    private readonly HashSet<string> intents = [];
    public void Save(string session, Draft draft) => drafts[session] = draft;
    public bool Submit(string session) => intents.Add(drafts[session].PaymentId);
    public int Count => intents.Count;
}
public sealed class PortalDispatcher(Func<string, PaymentView> lookup, Func<PaymentView,string> render)
{
    public string Receipt(string id) => render(lookup(id));
}
public sealed record SupportBundle(PaymentView Payment,string? Notice);
public sealed class SupportFacade(Func<string, PaymentView> read, Func<string, string?> notice)
{
    public SupportBundle Open(string id) => new(read(id),notice(id));
}

public static class ReceiptFormat
{
    private static readonly CultureInfo Brazil = CultureInfo.GetCultureInfo("pt-BR");
    public static string Money(long cents) => (cents / 100m).ToString("C2",Brazil);
    public static string Time(DateTimeOffset utc, TimeSpan offset) => utc.ToOffset(offset).ToString("HH:mm",Brazil);
    public static string Render(PaymentView view) =>
        $"Pix {System.Net.WebUtility.HtmlEncode(view.Id)} — {Money(view.Cents)} — {System.Net.WebUtility.HtmlEncode(view.Status)}";
}
