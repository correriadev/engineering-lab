using System.Text.Json;

namespace InstantPayments.Lessons.Operations.Portal;
public sealed record Draft(string PaymentId, long Amount);
public static class BrowserDrafts
{
    public static Draft Restore(string json, long authoritativeBalance)
    {
        var draft = JsonSerializer.Deserialize<Draft>(json) ?? throw new FormatException();
        if (draft.Amount <= 0 || draft.Amount > authoritativeBalance) throw new InvalidOperationException("balance");
        return draft;
    }
}
