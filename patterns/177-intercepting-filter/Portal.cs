namespace InstantPayments.Lessons.Operations.Portal;
public sealed record Request(string Correlation, string Recipient);
public static class PortalFilters
{
    public static Action<Request> Mask(Action<Request> next) => input => next(input with { Recipient = "***" });
    public static Action<Request> Log(Action<string> write, Action<Request> next) =>
        input => { write(input.Correlation + "/" + input.Recipient); next(input); };
}
