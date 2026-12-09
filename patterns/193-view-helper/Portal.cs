using System.Globalization;

namespace InstantPayments.Lessons.Operations.Portal;

public sealed record PaymentView(string Id, string Status, long Cents, int Version);

public static class ReceiptFormat
{
    private static readonly CultureInfo Brazil = CultureInfo.GetCultureInfo("pt-BR");
    public static string Money(long cents) => (cents / 100m).ToString("C2",Brazil);
    public static string Time(DateTimeOffset utc, TimeSpan offset) => utc.ToOffset(offset).ToString("HH:mm",Brazil);
    public static string Render(PaymentView view) =>
        $"Instant payment {System.Net.WebUtility.HtmlEncode(view.Id)} — {Money(view.Cents)} — {System.Net.WebUtility.HtmlEncode(view.Status)}";
}
